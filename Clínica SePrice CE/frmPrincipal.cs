using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Clínica_SePrice_CE.Datos;
using System.Data; // Ajusta el namespace si es necesario

namespace Clínica_SePrice_CE
{
    public partial class frmPrincipal : Form
    {
        internal string? rol;
        internal string? usuario;

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            lblIngreso.Text = "USUARIO: " + usuario + " " + "(" + rol + ")";

            // Configurar pestañas según el rol del usuario
            if (rol == "Administrador")
            {
                // Si el usuario es Administrador, remover la pestaña de Atención Médica
                tcMenuPrincipal.TabPages.RemoveAt(3);
            }
            else if (rol == "Medico")
            {
                // Si el usuario es Médico, remover todas las pestañas excepto la de Atención Médica
                for (int i = tcMenuPrincipal.TabPages.Count - 1; i >= 0; i--)
                {
                    if (i != 3)
                    {
                        tcMenuPrincipal.TabPages.RemoveAt(i);
                    }
                }
            }

            // Resto de tu código de inicialización...
            LoadPacientes();
            LoadEspecialidades();
            LoadMetodosReserva();
            ConfigureDateTimePicker();

            // Asociar eventos...
            cbEspecialidad.SelectedIndexChanged += cbEspecialidad_SelectedIndexChanged;
            cbProfesional.SelectedIndexChanged += cbProfesional_SelectedIndexChanged;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;

            CargarTurnos();

            if (cbEspecialidad.Items.Count > 0)
            {
                cbEspecialidad.SelectedIndex = 0;
                int idEspecialidad = ((KeyValuePair<int, string>)cbEspecialidad.SelectedItem).Key;
                LoadProfesionales(idEspecialidad);

                if (cbProfesional.Items.Count > 0)
                {
                    cbProfesional.SelectedIndex = 0;
                    LoadHorasDisponibles();
                }
            }
        }

        //INICIO PESTAÑA CANCELAR TURNO        
        private void CargarTurnos()
        {
            try
            {
                // Limpiar el DataGridView antes de cargar los datos para evitar duplicados
                dgvCancelarTurno.Columns.Clear();
                dgvCancelarTurno.DataSource = null;

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT 
                t.idTurno AS ID,
                t.fecha AS Fecha,
                t.hora AS Hora,
                CONCAT(p.nombre, ' ', p.apellido) AS Paciente,
                CONCAT(pm.nombre, ' ', pm.apellido) AS Profesional,
                e.nombre AS Especialidad,
                t.estado AS Estado
            FROM 
                turnos t
            JOIN 
                pacientes p ON t.idPaciente = p.idPaciente
            JOIN 
                profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico
            JOIN 
                especialidades e ON pm.idEspecialidad = e.idEspecialidad
            JOIN 
                franjas_horarias fh ON t.idFranjaHoraria = fh.idFranjaHoraria
            ORDER BY 
                t.idTurno ASC"; // Ordena por ID de forma ascendente

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Asigna el DataTable al DataGridView
                dgvCancelarTurno.AutoGenerateColumns = true;
                dgvCancelarTurno.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos: " + ex.Message);
            }
        }
        private void CancelarTurno()
        {
            try
            {
                int turnoId;
                if (int.TryParse(txtIdCancelarTurno.Text, out turnoId))
                {
                    using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                    {
                        conexion.Open();

                        // Primero, verificar el estado actual del turno
                        string queryEstado = "SELECT estado, idFranjaHoraria FROM turnos WHERE idTurno = @turnoId";
                        MySqlCommand commandEstado = new MySqlCommand(queryEstado, conexion);
                        commandEstado.Parameters.AddWithValue("@turnoId", turnoId);

                        using (MySqlDataReader reader = commandEstado.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string estadoActual = reader.GetString("estado");
                                int idFranjaHoraria = reader.GetInt32("idFranjaHoraria");

                                // Solo permite cancelar si el estado es "Programado"
                                if (estadoActual != "Programado")
                                {
                                    MessageBox.Show("Solo se pueden cancelar los turnos que están en estado 'Programado'.");
                                    return;
                                }

                                // Proceder a cancelar el turno y actualizar la franja horaria
                                reader.Close(); // Cerrar el DataReader antes de ejecutar otra consulta

                                // Iniciar una transacción para asegurar la integridad de los datos
                                MySqlTransaction transaction = conexion.BeginTransaction();

                                try
                                {
                                    // Actualizar el estado del turno a 'Cancelado'
                                    string queryCancelarTurno = "UPDATE turnos SET estado = 'Cancelado' WHERE idTurno = @turnoId";
                                    MySqlCommand cmdCancelarTurno = new MySqlCommand(queryCancelarTurno, conexion, transaction);
                                    cmdCancelarTurno.Parameters.AddWithValue("@turnoId", turnoId);
                                    cmdCancelarTurno.ExecuteNonQuery();

                                    // Actualizar la franja horaria para que esté disponible
                                    string queryActualizarFranja = "UPDATE franjas_horarias SET estaReservado = FALSE WHERE idFranjaHoraria = @idFranjaHoraria";
                                    MySqlCommand cmdActualizarFranja = new MySqlCommand(queryActualizarFranja, conexion, transaction);
                                    cmdActualizarFranja.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                                    cmdActualizarFranja.ExecuteNonQuery();

                                    // Confirmar la transacción
                                    transaction.Commit();

                                    MessageBox.Show("Turno cancelado exitosamente.");
                                    CargarTurnos(); // Refresca el DataGridView
                                }
                                catch (Exception ex)
                                {
                                    // Revertir la transacción en caso de error
                                    transaction.Rollback();
                                    MessageBox.Show("Error al cancelar el turno: " + ex.Message);
                                }
                            }
                            else
                            {
                                MessageBox.Show("No se encontró el turno con el ID especificado.");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Por favor ingrese un ID válido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar el turno: " + ex.Message);
            }
        }

        //FIN PESTAÑA CANCELAR TURNO

        //INICIO PESTAÑA ACREDITAR TURNO        
        private void CargarTurnosAcreditar()
        {
            try
            {
                dgvAcreditarTurno.Columns.Clear();
                dgvAcreditarTurno.DataSource = null;

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT 
                t.idTurno AS ID_Turno,
                CONCAT(p.nombre, ' ', p.apellido) AS Paciente,
                p.documentoIdentidad AS DNI,
                t.fecha AS Fecha,
                t.hora AS Hora,
                CONCAT(pm.nombre, ' ', pm.apellido) AS Profesional,
                t.estado AS Estado
            FROM 
                turnos t
            JOIN 
                pacientes p ON t.idPaciente = p.idPaciente
            JOIN 
                profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico
            ORDER BY 
                t.idTurno ASC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvAcreditarTurno.AutoGenerateColumns = true;
                dgvAcreditarTurno.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos: " + ex.Message);
            }
        }
        private void BuscarPorDNI()
        {
            try
            {
                string dni = txtBuscarDNI.Text.Trim();

                if (string.IsNullOrEmpty(dni))
                {
                    MessageBox.Show("Por favor, ingrese un documento de identidad (DNI).");
                    return;
                }

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT 
                t.idTurno AS ID_Turno,
                CONCAT(p.nombre, ' ', p.apellido) AS Paciente,
                t.fecha AS Fecha,
                t.hora AS Hora,
                CONCAT(pm.nombre, ' ', pm.apellido) AS Profesional,
                t.estado AS Estado
            FROM 
                turnos t
            JOIN 
                pacientes p ON t.idPaciente = p.idPaciente
            JOIN 
                profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico
            WHERE 
                p.documentoIdentidad = @dni AND t.estado = 'Programado'
            ORDER BY 
                t.idTurno ASC";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@dni", dni);

                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Actualizar el DataGridView con los datos del paciente filtrados por DNI
                    dgvAcreditarTurno.DataSource = dt;
                    dgvAcreditarTurno.AutoGenerateColumns = true;

                    // Cargar los turnos en el ComboBox para selección
                    cbTurnos.DisplayMember = "ID_Turno";
                    cbTurnos.ValueMember = "ID_Turno";
                    cbTurnos.DataSource = dt;

                    groupBoxPago.Enabled = true;  // Habilita el grupo de pago
                }
                else
                {
                    MessageBox.Show("No se encontraron turnos programados para el DNI ingresado.");
                    groupBoxPago.Enabled = false;
                    cbTurnos.DataSource = null;
                    dgvAcreditarTurno.DataSource = null;  // Limpiar el DataGridView si no hay resultados
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el turno: " + ex.Message);
            }
        }
        private void cbTurnos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTurnos.SelectedValue != null)
            {
                int turnoId = Convert.ToInt32(cbTurnos.SelectedValue);
                CargarDetallesPago(turnoId);
            }
        }
        private void CargarDetallesPago(int turnoId)
        {
            try
            {
                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT 
                IFNULL(p.obraSocial, 'Particular') AS ObraSocial,
                pm.tarifaPorConsulta AS Monto
            FROM 
                turnos t
            JOIN 
                pacientes p ON t.idPaciente = p.idPaciente
            JOIN 
                profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico
            WHERE 
                t.idTurno = @turnoId";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@turnoId", turnoId);

                conexion.Open();
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Obtener nombre de la obra social o indicar "Particular" si no tiene
                        string obraSocial = reader["ObraSocial"].ToString();
                        string modalidadObraSocial = (obraSocial != "Particular") ? $"Obra Social: {obraSocial}" : "Particular";

                        // Carga modalidad de pago con las opciones solicitadas
                        cbMetodoPago.Items.Clear();
                        cbMetodoPago.Items.Add(modalidadObraSocial);
                        cbMetodoPago.Items.Add("Tarjeta");
                        cbMetodoPago.Items.Add("Efectivo");
                        cbMetodoPago.Items.Add("Transferencia");
                        cbMetodoPago.SelectedIndex = 0;

                        // Carga monto asociado al profesional médico
                        txtMonto.Text = reader["Monto"].ToString();

                        // Habilita el groupBox de pago solo cuando se cargan los datos
                        groupBoxPago.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron detalles de pago para el turno seleccionado.");
                    }
                }
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalles de pago: " + ex.Message);
            }
        }
        private void AcreditarTurno()
        {
            try
            {
                if (cbTurnos.SelectedValue == null || string.IsNullOrEmpty(cbMetodoPago.Text))
                {
                    MessageBox.Show("Seleccione un turno y complete los datos de pago.");
                    return;
                }

                int turnoId = Convert.ToInt32(cbTurnos.SelectedValue);
                string metodoPago = cbMetodoPago.Text;
                decimal monto = Convert.ToDecimal(txtMonto.Text);
                DateTime horaAcreditacion = DateTime.Now; // Obtiene la hora actual del sistema

                using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                {
                    conexion.Open();

                    // Verificar el estado actual del turno
                    string checkEstadoQuery = "SELECT estado FROM turnos WHERE idTurno = @turnoId";
                    MySqlCommand checkEstadoCommand = new MySqlCommand(checkEstadoQuery, conexion);
                    checkEstadoCommand.Parameters.AddWithValue("@turnoId", turnoId);
                    string estadoActual = checkEstadoCommand.ExecuteScalar()?.ToString();

                    if (estadoActual == "Acreditado")
                    {
                        MessageBox.Show("El turno ya está acreditado y no se puede pagar nuevamente.");
                        return;
                    }

                    // Iniciar una transacción para asegurar la integridad de los datos
                    MySqlTransaction transaction = conexion.BeginTransaction();

                    try
                    {
                        // Actualizar el estado del turno a "Acreditado" y registrar la hora de acreditación
                        string updateTurnoQuery = @"
                    UPDATE turnos 
                    SET estado = 'Acreditado', 
                        horaAcreditacion = @horaAcreditacion 
                    WHERE idTurno = @turnoId";
                        MySqlCommand updateTurnoCommand = new MySqlCommand(updateTurnoQuery, conexion, transaction);
                        updateTurnoCommand.Parameters.AddWithValue("@turnoId", turnoId);
                        updateTurnoCommand.Parameters.AddWithValue("@horaAcreditacion", horaAcreditacion);
                        updateTurnoCommand.ExecuteNonQuery();

                        // Insertar registro de pago en la tabla "pagos"
                        string insertPagoQuery = @"
                    INSERT INTO pagos (monto, fecha, metodo, estado, idPaciente, idTurno) 
                    VALUES (@monto, CURDATE(), @metodoPago, 'Pagado', 
                            (SELECT idPaciente FROM turnos WHERE idTurno = @turnoId), @turnoId)";
                        MySqlCommand insertPagoCommand = new MySqlCommand(insertPagoQuery, conexion, transaction);
                        insertPagoCommand.Parameters.AddWithValue("@turnoId", turnoId);
                        insertPagoCommand.Parameters.AddWithValue("@metodoPago", metodoPago);
                        insertPagoCommand.Parameters.AddWithValue("@monto", monto);
                        insertPagoCommand.ExecuteNonQuery();

                        // Confirmar la transacción
                        transaction.Commit();

                        MessageBox.Show("Turno acreditado y pago registrado exitosamente.");
                        CargarTurnosAcreditar(); // Refresca el DataGridView
                    }
                    catch (Exception ex)
                    {
                        // Revertir la transacción en caso de error
                        transaction.Rollback();
                        MessageBox.Show("Error al acreditar el turno: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al acreditar el turno: " + ex.Message);
            }
        }


        private void Cancelar()
        {
            txtBuscarDNI.Clear();
            cbTurnos.DataSource = null;
            cbTurnos.Items.Clear();
            cbMetodoPago.Items.Clear();
            cbMetodoPago.Items.Clear();
            txtMonto.Clear();
            groupBoxPago.Enabled = false;
        }

        //FIN PESTAÑA ACREDITAR TURNO

        //INICIO PESTAÑA ATENCIÓN MEDICA

        private void CargarPacientesEnEspera()
        {
            try
            {
                dgvPacientesEnEspera.Columns.Clear();
                dgvPacientesEnEspera.DataSource = null;
                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT 
                t.idTurno,
                CONCAT(p.nombre, ' ', p.apellido) AS Paciente,
                p.documentoIdentidad AS DNI,
                t.horaAcreditacion AS Hora_Acreditacion,
                IFNULL(p.obraSocial, 'Particular') AS Obra_Social
            FROM 
                turnos t
            JOIN 
                pacientes p ON t.idPaciente = p.idPaciente
            WHERE 
                t.estado = 'Acreditado'
            ORDER BY 
                t.horaAcreditacion ASC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Cargar el DataGridView
                dgvPacientesEnEspera.DataSource = dt;

                // Cargar el ComboBox con los mismos datos
                cbPacientesEnEspera.DisplayMember = "Paciente";
                cbPacientesEnEspera.ValueMember = "idTurno";
                cbPacientesEnEspera.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los pacientes en espera: " + ex.Message);
            }
        }

        private void btnAtenderPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbPacientesEnEspera.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un paciente de la lista para atender.");
                    return;
                }

                int turnoId = Convert.ToInt32(cbPacientesEnEspera.SelectedValue);

                // Actualizar el estado del turno a "Finalizado"
                using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                {
                    conexion.Open();

                    string updateTurnoQuery = "UPDATE turnos SET estado = 'Finalizado' WHERE idTurno = @turnoId";
                    MySqlCommand updateTurnoCommand = new MySqlCommand(updateTurnoQuery, conexion);
                    updateTurnoCommand.Parameters.AddWithValue("@turnoId", turnoId);

                    int rowsAffected = updateTurnoCommand.ExecuteNonQuery();
                    conexion.Close();

                    if (rowsAffected > 0)
                    {
                        // Remover el paciente de dgvPacientesEnEspera y cbPacientesEnEspera
                        foreach (DataGridViewRow row in dgvPacientesEnEspera.Rows)
                        {
                            if (Convert.ToInt32(row.Cells["idTurno"].Value) == turnoId)
                            {
                                dgvPacientesEnEspera.Rows.Remove(row);
                                break;
                            }
                        }

                        // Actualizar el ComboBox
                        DataTable dt = (DataTable)cbPacientesEnEspera.DataSource;
                        DataRow[] rows = dt.Select("idTurno = " + turnoId);
                        if (rows.Length > 0)
                        {
                            dt.Rows.Remove(rows[0]);
                        }

                        MessageBox.Show("El paciente ha sido atendido y su turno finalizado.");
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el estado del turno.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al atender al paciente: " + ex.Message);
            }
        }


        private void BuscarHistoriaClinica()
        {
            try
            {
                string dni = txtBuscarDNIHistoriaClinica.Text.Trim();

                if (string.IsNullOrEmpty(dni))
                {
                    MessageBox.Show("Por favor, ingrese un documento de identidad (DNI).");
                    return;
                }

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT hc.notas
            FROM historias_clinicas hc
            JOIN pacientes p ON hc.idPaciente = p.idPaciente
            WHERE p.documentoIdentidad = @dni";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@dni", dni);

                conexion.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    txtHistoriaClinica.Text = result.ToString();
                }
                else
                {
                    MessageBox.Show("No se encontró historia clínica para el DNI ingresado.");
                    txtHistoriaClinica.Clear();
                }

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar la historia clínica: " + ex.Message);
            }
        }



        private void btnBuscarPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                string dni = txtBuscarDNIHistoriaClinica.Text.Trim();

                if (string.IsNullOrEmpty(dni))
                {
                    MessageBox.Show("Por favor, ingrese un documento de identidad (DNI).");
                    return;
                }

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            SELECT hc.notas
            FROM historias_clinicas hc
            JOIN pacientes p ON hc.idPaciente = p.idPaciente
            WHERE p.documentoIdentidad = @dni";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@dni", dni);

                conexion.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    txtHistoriaClinica.Text = result.ToString();
                    txtHistoriaClinica.ReadOnly = true; // Desactiva la edición
                }
                else
                {
                    MessageBox.Show("No se encontró historia clínica para el DNI ingresado.");
                    txtHistoriaClinica.Clear();
                    txtHistoriaClinica.ReadOnly = true; // Desactiva la edición si no se encuentra nada
                }

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar la historia clínica: " + ex.Message);
            }
        }



        private void btnGuardarCambiosHistoriaClinica_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica que se haya ingresado un DNI y que haya contenido en txtHistoriaClinica
                if (string.IsNullOrEmpty(txtBuscarDNIHistoriaClinica.Text) || string.IsNullOrEmpty(txtHistoriaClinica.Text))
                {
                    MessageBox.Show("Por favor, ingrese un DNI y las notas de la historia clínica.");
                    return;
                }

                string dni = txtBuscarDNIHistoriaClinica.Text.Trim();
                string notas = txtHistoriaClinica.Text;

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            UPDATE historias_clinicas hc
            JOIN pacientes p ON hc.idPaciente = p.idPaciente
            SET hc.notas = @notas
            WHERE p.documentoIdentidad = @dni";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@dni", dni);
                command.Parameters.AddWithValue("@notas", notas);

                conexion.Open();
                int rowsAffected = command.ExecuteNonQuery();
                conexion.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cambios en la historia clínica guardados exitosamente.");
                    txtHistoriaClinica.ReadOnly = true; // Desactiva la edición después de guardar
                }
                else
                {
                    MessageBox.Show("No se encontró historia clínica para actualizar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios en la historia clínica: " + ex.Message);
            }
        }


        //FIN PESTAÑA ATENCIÓN MEDICA

        //INICIO PESTAÑA LIQUIDACIONES


        // Evento para cuando cambia el año seleccionado en comboBoxYear
        private void comboBoxYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxYear.SelectedItem != null)
            {
                int selectedYear = int.Parse(comboBoxYear.SelectedItem.ToString());
                LlenarComboBoxMeses(selectedYear);
            }
        }

        // Llenar comboBoxMonth con meses que tienen datos en el año seleccionado
        private void LlenarComboBoxMeses(int year)
        {
            comboBoxMonth.Items.Clear(); // Limpiar el combo de meses antes de llenarlo

            try
            {
                using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                {
                    conexion.Open();

                    // Cargar los meses que tienen datos de turnos finalizados para el año seleccionado
                    string query = @"
            SELECT DISTINCT MONTH(t.fecha) AS Mes
            FROM turnos t
            JOIN profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico
            WHERE YEAR(t.fecha) = @year AND t.estado = 'Finalizado'
            ORDER BY Mes";

                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@year", year);

                    MySqlDataReader readerMonth = cmd.ExecuteReader();
                    while (readerMonth.Read())
                    {
                        int month = readerMonth.GetInt32("Mes");
                        comboBoxMonth.Items.Add(month);
                    }
                    readerMonth.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al llenar el combo box de meses: " + ex.Message);
            }
        }

        // Llenar comboBoxYear al entrar en la pestaña de liquidaciones
        private void CargarLiquidaciones()
        {
            comboBoxYear.Items.Clear();
            comboBoxMonth.Items.Clear();

            try
            {
                dataGridViewLiquidaciones.Columns.Clear();
                dataGridViewLiquidaciones.DataSource = null;

                using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                {
                    conexion.Open();

                    // Llenar combo de años solo si hay registros de liquidaciones
                    string query = @"
                SELECT DISTINCT YEAR(fecha) AS Año 
                FROM agendas 
                WHERE EXISTS (
                    SELECT 1 
                    FROM turnos t 
                    JOIN profesionales_medicos pm ON t.idProfesionalMedico = pm.idProfesionalMedico 
                    WHERE t.fecha = agendas.fecha
                )
                ORDER BY Año";

                    MySqlCommand cmdYear = new MySqlCommand(query, conexion);
                    MySqlDataReader readerYear = cmdYear.ExecuteReader();
                    while (readerYear.Read())
                    {
                        int year = readerYear.GetInt32("Año");
                        comboBoxYear.Items.Add(year);
                    }
                    readerYear.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al llenar los combo boxes de años: " + ex.Message);
            }
        }

        private void GenerarLiquidaciones()
        {
            if (comboBoxYear.SelectedItem == null || comboBoxMonth.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un año y un mes.");
                return;
            }

            int year = int.Parse(comboBoxYear.SelectedItem.ToString());
            int month = int.Parse(comboBoxMonth.SelectedItem.ToString());

            // Calcular el primer día y el último día del mes
            DateTime fechaInicio = new DateTime(year, month, 1);
            DateTime fechaFin = fechaInicio.AddMonths(1).AddDays(-1); // Último día del mes

            try
            {
                using (MySqlConnection conexion = Conexion.GetInstancia().CrearConexion())
                {
                    conexion.Open();

                    string query = @"
            SELECT pm.idProfesionalMedico AS ID, 
                   CONCAT(pm.nombre, ' ', pm.apellido) AS Profesional,
                   @fechaInicio AS FechaInicio,
                   @fechaFin AS FechaFin,
                   COUNT(t.idTurno) AS NumeroPacientes,
                   COUNT(t.idTurno) * pm.tarifaPorConsulta AS MontoTotal
            FROM agendas a
            JOIN profesionales_medicos pm ON a.idProfesionalMedico = pm.idProfesionalMedico
            JOIN turnos t ON t.idProfesionalMedico = pm.idProfesionalMedico AND t.fecha = a.fecha
            JOIN pacientes p ON p.idPaciente = t.idPaciente
            WHERE t.fecha BETWEEN @fechaInicio AND @fechaFin AND t.estado = 'Finalizado'
            GROUP BY pm.idProfesionalMedico, pm.nombre, pm.apellido, pm.tarifaPorConsulta";

                    MySqlCommand cmd = new MySqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@fechaFin", fechaFin);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Mostrar resultados en el DataGridView
                    dataGridViewLiquidaciones.DataSource = dataTable;

                    // Limpiar los ComboBox después de generar las liquidaciones
                    comboBoxYear.SelectedIndex = -1;
                    comboBoxMonth.SelectedIndex = -1;

                    // Calcular el monto total
                    CalcularMontoTotal(dataTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar las liquidaciones: " + ex.Message);
            }
        }


        private void CalcularMontoTotal(DataTable dataTable)
        {
            if (dataTable.Rows.Count > 0)
            {
                // Sumar el monto total de todas las filas
                decimal total = dataTable.AsEnumerable()
                                          .Sum(row => row.Field<decimal>("MontoTotal"));

                // Crear una nueva fila para el total
                DataRow totalRow = dataTable.NewRow();
                totalRow["Profesional"] = "Total";
                totalRow["MontoTotal"] = total;

                // Agregar la fila al DataTable
                dataTable.Rows.Add(totalRow);
            }
        }









        public frmPrincipal(EventHandler tcMenuPrincipalEnter)
        {
            InitializeComponent();
            comboBoxYear.SelectedIndexChanged += comboBoxYear_SelectedIndexChanged;


            // Asocia el evento Enter de la segunda pestaña al método de carga
            tcMenuPrincipal.TabPages[1].Enter += new EventHandler(tcMenuPrincipal_Enter1);

            //Acreditar turno
            tcMenuPrincipal.TabPages[2].Enter += new EventHandler(tcMenuPrincipal_Enter2);


            tcMenuPrincipal.TabPages[3].Enter += new EventHandler(tcMenuPrincipal_Enter3);

            //Liquidación honorarios
            tcMenuPrincipal.TabPages[4].Enter += new EventHandler(tcMenuPrincipal_Enter4);



            // No es necesario asociar el evento Load aquí si ya está asociado en el Diseñador
            // this.Load += frmPrincipal_Load;
            this.FormClosed += frmPrincipal_FormClosed;
        }

        private void tcMenuPrincipal_Enter1(object sender, EventArgs e)
        {
            CargarTurnos();
        }

        private void tcMenuPrincipal_Enter2(object sender, EventArgs e)
        {
            CargarTurnosAcreditar();
        }

        private void tcMenuPrincipal_Enter3(object sender, EventArgs e)
        {
            CargarPacientesEnEspera();

        }

        private void tcMenuPrincipal_Enter4(object? sender, EventArgs e)
        {
            CargarLiquidaciones();

        }


        private void frmPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }



        // Método para cargar pacientes en cbPaciente
        private void LoadPacientes()
        {
            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string query = "SELECT idPaciente, CONCAT(nombre, ' ', apellido) AS NombreCompleto FROM pacientes";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<int, string> pacientes = new Dictionary<int, string>();
                    while (reader.Read())
                    {
                        pacientes.Add(reader.GetInt32("idPaciente"), reader.GetString("NombreCompleto"));
                    }

                    cbPaciente.DataSource = new BindingSource(pacientes, null);
                    cbPaciente.DisplayMember = "Value";
                    cbPaciente.ValueMember = "Key";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar pacientes: " + ex.Message);
                }
            }
        }

        // Método para cargar especialidades en cbEspecialidad
        private void LoadEspecialidades()
        {
            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string query = "SELECT idEspecialidad, nombre FROM especialidades";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<int, string> especialidades = new Dictionary<int, string>();
                    while (reader.Read())
                    {
                        especialidades.Add(reader.GetInt32("idEspecialidad"), reader.GetString("nombre"));
                    }

                    cbEspecialidad.DataSource = new BindingSource(especialidades, null);
                    cbEspecialidad.DisplayMember = "Value";
                    cbEspecialidad.ValueMember = "Key";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar especialidades: " + ex.Message);
                }
            }
        }

        // Evento y método para cargar profesionales en cbProfesional al seleccionar una especialidad
        private void cbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbEspecialidad.SelectedItem != null)
            {
                int idEspecialidad = ((KeyValuePair<int, string>)cbEspecialidad.SelectedItem).Key;
                LoadProfesionales(idEspecialidad);
            }
        }

        private void LoadProfesionales(int idEspecialidad)
        {
            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string query = "SELECT idProfesionalMedico, CONCAT(nombre, ' ', apellido) AS NombreCompleto FROM profesionales_medicos WHERE idEspecialidad = @idEspecialidad";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idEspecialidad", idEspecialidad);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<int, string> profesionales = new Dictionary<int, string>();
                    while (reader.Read())
                    {
                        profesionales.Add(reader.GetInt32("idProfesionalMedico"), reader.GetString("NombreCompleto"));
                    }

                    cbProfesional.DataSource = new BindingSource(profesionales, null);
                    cbProfesional.DisplayMember = "Value";
                    cbProfesional.ValueMember = "Key";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar profesionales: " + ex.Message);
                }
            }
        }

        // Configurar DateTimePicker para limitar la selección a los próximos 30 días
        private void ConfigureDateTimePicker()
        {
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.MaxDate = DateTime.Today.AddDays(30);
        }

        // Eventos y métodos para cargar horarios disponibles en cbHora al seleccionar fecha o profesional
        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            LoadHorasDisponibles();
        }

        private void cbProfesional_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHorasDisponibles();
        }

        private void LoadHorasDisponibles()
        {
            if (cbProfesional.SelectedItem == null)
            {
                cbHora.DataSource = null;
                return;
            }

            int idProfesional = ((KeyValuePair<int, string>)cbProfesional.SelectedItem).Key;
            DateTime fechaSeleccionada = dtpFecha.Value.Date;

            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string query = @"
                    SELECT fh.idFranjaHoraria, fh.horaInicio, fh.horaFin
                    FROM agendas a
                    INNER JOIN franjas_horarias fh ON a.idAgenda = fh.idAgenda
                    WHERE a.idProfesionalMedico = @idProfesional
                    AND a.fecha = @fechaSeleccionada
                    AND fh.estaReservado = FALSE";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idProfesional", idProfesional);
                cmd.Parameters.AddWithValue("@fechaSeleccionada", fechaSeleccionada);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Dictionary<int, string> horasDisponibles = new Dictionary<int, string>();
                    while (reader.Read())
                    {
                        int idFranjaHoraria = reader.GetInt32("idFranjaHoraria");
                        TimeSpan horaInicio = reader.GetTimeSpan("horaInicio");
                        TimeSpan horaFin = reader.GetTimeSpan("horaFin");
                        string horario = $"{horaInicio} - {horaFin}";
                        horasDisponibles.Add(idFranjaHoraria, horario);
                    }

                    cbHora.DataSource = new BindingSource(horasDisponibles, null);
                    cbHora.DisplayMember = "Value";
                    cbHora.ValueMember = "Key";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar horarios disponibles: " + ex.Message);
                }
            }
        }

        // Método para cargar métodos de reserva en cbMetodoReserva
        private void LoadMetodosReserva()
        {
            Dictionary<string, string> metodosReserva = new Dictionary<string, string>()
            {
                { "Personal", "Personal" },
                { "Telefónico", "Telefónico" }
            };

            cbMetodoReserva.DataSource = new BindingSource(metodosReserva, null);
            cbMetodoReserva.DisplayMember = "Value";
            cbMetodoReserva.ValueMember = "Key";
        }

        // Evento y método para agendar turno al hacer clic en btnAgendarTurno
        private void btnAgendarTurno_Click(object sender, EventArgs e)
        {
            AgendarTurno();
        }

        private void AgendarTurno()
        {
            if (cbPaciente.SelectedItem == null || cbProfesional.SelectedItem == null || cbHora.SelectedItem == null || cbMetodoReserva.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            int idPaciente = ((KeyValuePair<int, string>)cbPaciente.SelectedItem).Key;
            int idProfesional = ((KeyValuePair<int, string>)cbProfesional.SelectedItem).Key;
            int idFranjaHoraria = ((KeyValuePair<int, string>)cbHora.SelectedItem).Key;
            string metodoReserva = cbMetodoReserva.SelectedValue.ToString();
            DateTime fechaSeleccionada = dtpFecha.Value.Date;

            // Obtener detalles de la franja horaria seleccionada
            TimeSpan horaInicio;
            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string queryFranja = "SELECT horaInicio FROM franjas_horarias WHERE idFranjaHoraria = @idFranjaHoraria";
                MySqlCommand cmdFranja = new MySqlCommand(queryFranja, conn);
                cmdFranja.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);

                try
                {
                    conn.Open();
                    object result = cmdFranja.ExecuteScalar();
                    if (result != null)
                    {
                        horaInicio = (TimeSpan)result;
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la franja horaria seleccionada.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener la hora de inicio: " + ex.Message);
                    return;
                }
            }

            // Calcular 'horaAtencion' combinando la fecha y 'horaInicio'
            DateTime horaAtencion = fechaSeleccionada.Add(horaInicio);

            // Insertar el turno en la tabla 'turnos' y actualizar 'franjas_horarias'
            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                string insertTurno = @"
                    INSERT INTO turnos (fecha, hora, estado, metodoReserva, modalidadPago, horaAcreditacion, tiempoEspera, horaAtencion, idPaciente, idProfesionalMedico, idFranjaHoraria)
                    VALUES (@fecha, @hora, 'Programado', @metodoReserva, 'Por definir', NOW(), 0, @horaAtencion, @idPaciente, @idProfesionalMedico, @idFranjaHoraria);
                    UPDATE franjas_horarias SET estaReservado = TRUE WHERE idFranjaHoraria = @idFranjaHoraria;";
                MySqlCommand cmd = new MySqlCommand(insertTurno, conn);
                cmd.Parameters.AddWithValue("@fecha", fechaSeleccionada);
                cmd.Parameters.AddWithValue("@hora", horaInicio);
                cmd.Parameters.AddWithValue("@metodoReserva", metodoReserva);
                cmd.Parameters.AddWithValue("@horaAtencion", horaAtencion);
                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);
                cmd.Parameters.AddWithValue("@idProfesionalMedico", idProfesional);
                cmd.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Turno agendado correctamente.");
                    // Actualizar los horarios disponibles
                    LoadHorasDisponibles();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al agendar el turno: " + ex.Message);
                }
            }
        }

        private void txtIdCancelarTurno_Enter(object sender, EventArgs e)
        {
            /* este evento se ejecuta cuando llega el foco */
            if (txtIdCancelarTurno.Text == "Ingrese número de id")
            {
                txtIdCancelarTurno.Text = "";
            }

        }

        private void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            CancelarTurno();
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarPorDNI();
        }

        private void btnAcreditarTurno_Click(object sender, EventArgs e)
        {
            AcreditarTurno();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Limpiar campos de búsqueda y selección
            txtBuscarDNI.Clear();
            cbTurnos.DataSource = null;
            cbMetodoPago.SelectedIndex = -1;
            txtMonto.Clear();
            groupBoxPago.Enabled = false;

            // Recargar el DataGridView con la lista completa de turnos
            CargarTurnosAcreditar();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblBuscarPaciente_Click(object sender, EventArgs e)
        {

        }

        private void txtIdCancelarTurno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBuscarDNIHistoriaClinica_Enter(object sender, EventArgs e)
        {
            if (txtBuscarDNIHistoriaClinica.Text == "Ingrese número de DNI")
            {
                txtBuscarDNIHistoriaClinica.Text = "";
            }
        }

        private void btnEditarHistoriaClinica_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHistoriaClinica.Text))
            {
                txtHistoriaClinica.ReadOnly = false; // Habilita la edición
                MessageBox.Show("Ahora puede editar la historia clínica.");
            }
            else
            {
                MessageBox.Show("No hay historia clínica cargada para editar.");
            }
        }


        private void btnGuardarCambiosHistoriaClinica_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Verifica que se haya ingresado un DNI y que haya contenido en txtHistoriaClinica
                if (string.IsNullOrEmpty(txtBuscarDNIHistoriaClinica.Text) || string.IsNullOrEmpty(txtHistoriaClinica.Text))
                {
                    MessageBox.Show("Por favor, ingrese un DNI y las notas de la historia clínica.");
                    return;
                }

                string dni = txtBuscarDNIHistoriaClinica.Text.Trim();
                string notas = txtHistoriaClinica.Text;

                MySqlConnection conexion = Conexion.GetInstancia().CrearConexion();
                string query = @"
            UPDATE historias_clinicas hc
            JOIN pacientes p ON hc.idPaciente = p.idPaciente
            SET hc.notas = @notas
            WHERE p.documentoIdentidad = @dni";

                MySqlCommand command = new MySqlCommand(query, conexion);
                command.Parameters.AddWithValue("@dni", dni);
                command.Parameters.AddWithValue("@notas", notas);

                conexion.Open();
                int rowsAffected = command.ExecuteNonQuery();
                conexion.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cambios en la historia clínica guardados exitosamente.");
                    txtHistoriaClinica.ReadOnly = true; // Desactiva la edición después de guardar
                }
                else
                {
                    MessageBox.Show("No se encontró historia clínica para actualizar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios en la historia clínica: " + ex.Message);
            }
        }

        private void btnLiquidaciones_Click(object sender, EventArgs e)
        {
            GenerarLiquidaciones();

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void txtBuscarDNI_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            CargarTurnosAcreditar();
        }
    }
}
