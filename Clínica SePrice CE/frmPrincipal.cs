using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Clínica_SePrice_CE.Datos;
using System.Data; // Ajusta el namespace si es necesario
using System.Drawing.Printing;


namespace Clínica_SePrice_CE
{
    public partial class frmPrincipal : Form
    {
        //INICIO CODIGO DE IMPRESION
        private PrintDocument printDocument = new PrintDocument();
        private int currentRow;

        private Bitmap dataGridViewBitmap;

        private void btnImprimirComprobante_Click(object sender, EventArgs e)
        {

            if (dataGridViewLiquidaciones.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para imprimir.", "AVISO DEL SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Oculta el botón de impresión mientras se genera el documento
            btnImprimirComprobante.Visible = false;

            // Configura el documento de impresión
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);

            // Lanza la impresión
            printDocument.Print();

            // Vuelve a mostrar el botón de impresión
            btnImprimirComprobante.Visible = true;

            MessageBox.Show("Operación exitosa", "AVISO DEL SISTEMA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private Bitmap CapturarDataGridViewComoImagen(DataGridView dgv)
        {
            int originalHeight = dgv.Height;
            dgv.Height = dgv.RowCount * dgv.RowTemplate.Height; // Expande para capturar todas las filas

            Bitmap bitmap = new Bitmap(dgv.Width, dgv.Height);
            dgv.DrawToBitmap(bitmap, new Rectangle(0, 0, dgv.Width, dgv.Height));

            dgv.Height = originalHeight; // Restaura la altura original del DataGridView
            return bitmap;
        }


        public frmPrincipal()
        {
            InitializeComponent();

            // Asocia el evento PrintPage
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);

            // Asociar el evento Enter de la pestaña de "Agendar Turnos"
            tcMenuPrincipal.TabPages[0].Enter += new EventHandler(tcMenuPrincipal_EnterAgendarTurnos);
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Obtiene el tamaño del DataGridView para capturarlo en un Bitmap
            int width = dataGridViewLiquidaciones.Width;
            int height = dataGridViewLiquidaciones.Height;
            Rectangle bounds = new Rectangle(0, 0, width, height);

            // Captura el DataGridView en un Bitmap
            Bitmap img = new Bitmap(width, height);
            dataGridViewLiquidaciones.DrawToBitmap(img, bounds);

            // Dibuja el Bitmap centrado en la página de impresión
            Point printPosition = new Point(e.MarginBounds.Left, e.MarginBounds.Top);
            e.Graphics.DrawImage(img, printPosition);
        }

        //FIN CODIGO DE IMPRESION



        //INICIO CONFIGURACIONES DE PESTEAÑAS Y MENU PRINCIPAL


        internal string? rol;
        internal string? usuario;

        private void frmPrincipal_Load(object sender, EventArgs e)

        {
            // Actualizar turnos disponibles cuano se entra
            tcMenuPrincipal.TabPages[0].Enter += new EventHandler(tcMenuPrincipal_EnterAgendarTurnos);


            lblIngreso.Text = "USUARIO: " + usuario + " " + "(" + rol + ")";

            // Configurar pestañas según el rol del usuario
            if (rol == "Administrador")
            {
                // Si el usuario es Administrador, remover la pestaña de Atención Médica
                tcMenuPrincipal.TabPages.RemoveAt(3);
            }
            else if (rol == "Medico")
            {
                tcMenuPrincipal.TabPages.RemoveAt(2);
                tcMenuPrincipal.TabPages.RemoveAt(3);

                /*
                 // Si el usuario es Médico, remover todas las pestañas excepto la de Atención Médica
                 for (int i = tcMenuPrincipal.TabPages.Count - 1; i >= 0; i--)
                 {
                     if (i != 3)
                     {
                         tcMenuPrincipal.TabPages.RemoveAt(i);
                     }
                 }
                */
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


        //FIN CONFIGURACIONES DE PESTEAÑAS Y MENU PRINCIPAL
        //

        //INICIO AGENDAR TURNO (PESTAÑA 1/5)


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
                // Consulta que selecciona solo las especialidades con al menos un médico asociado
                string query = @"
            SELECT DISTINCT e.idEspecialidad, e.nombre
            FROM especialidades e
            JOIN profesionales_medicos pm ON e.idEspecialidad = pm.idEspecialidad";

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
                btnAgendarTurno.Enabled = false; // Deshabilita el botón si no hay profesional seleccionado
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

                    if (horasDisponibles.Count > 0)
                    {
                        cbHora.DataSource = new BindingSource(horasDisponibles, null);
                        cbHora.DisplayMember = "Value";
                        cbHora.ValueMember = "Key";
                        btnAgendarTurno.Enabled = true; // Habilitar si hay horarios disponibles
                    }
                    else
                    {
                        // Agregar un ítem indicando que no hay horarios disponibles
                        Dictionary<int, string> noDisponibles = new Dictionary<int, string>
                {
                    { -1, "No hay horarios disponibles" }
                };
                        cbHora.DataSource = new BindingSource(noDisponibles, null);
                        cbHora.DisplayMember = "Value";
                        cbHora.ValueMember = "Key";
                        btnAgendarTurno.Enabled = false; // Deshabilitar el botón si no hay horarios
                    }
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

        private void ckbSobreturno_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbSobreturno.Checked)
            {
                lblHoraSobreturno.Enabled = true;
                cbSobreturno.Enabled = true;
                lblHora.Enabled = false;
                cbHora.Enabled = false;
                CargarSobreturnos();
            }
            else
            {
                lblHoraSobreturno.Enabled = false;
                cbSobreturno.Enabled = false;
                lblHora.Enabled = true;
                cbHora.Enabled = true;
                btnAgendarTurno.Enabled = true;
            }
        }

        private void CargarSobreturnos()
        {
            if (cbProfesional.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un profesional.");
                return;
            }

            int idProfesional = ((KeyValuePair<int, string>)cbProfesional.SelectedItem).Key;
            DateTime fechaSeleccionada = dtpFecha.Value.Date;

            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                conn.Open();

                // Consulta para contar la cantidad de sobreturnos ya asignados en franjas horarias de este idAgenda
                string countSobreturnosQuery = @"
            SELECT COUNT(*) 
            FROM franjas_horarias fh
            JOIN agendas a ON fh.idAgenda = a.idAgenda
            WHERE a.fecha = @fechaSeleccionada 
            AND a.idProfesionalMedico = @idProfesional
            AND fh.sobreturnoDisponible = 0";

                MySqlCommand countCmd = new MySqlCommand(countSobreturnosQuery, conn);
                countCmd.Parameters.AddWithValue("@fechaSeleccionada", fechaSeleccionada);
                countCmd.Parameters.AddWithValue("@idProfesional", idProfesional);

                int totalSobreturnosAsignados = Convert.ToInt32(countCmd.ExecuteScalar());

                // Si ya se asignaron 8 o más sobreturnos, deshabilitar la opción de sobreturno
                if (totalSobreturnosAsignados >= 8)
                {
                    MessageBox.Show("No se pueden dar más sobreturnos para este día.");
                    cbSobreturno.Enabled = false;
                    btnAgendarTurno.Enabled = false;
                    return;
                }

                // Cargar los sobreturnos disponibles para el profesional y fecha seleccionada
                string query = @"
            SELECT fh.idFranjaHoraria, CONCAT(fh.horaInicio, ' - ', fh.horaFin) AS Horario
            FROM franjas_horarias fh
            JOIN agendas a ON fh.idAgenda = a.idAgenda
            WHERE a.idProfesionalMedico = @idProfesional 
            AND a.fecha = @fechaSeleccionada 
            AND fh.sobreturnoDisponible = 1 
            AND fh.estaReservado = TRUE";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fechaSeleccionada", fechaSeleccionada);
                cmd.Parameters.AddWithValue("@idProfesional", idProfesional);

                try
                {
                    MySqlDataReader reader = cmd.ExecuteReader();
                    Dictionary<int, string> sobreturnos = new Dictionary<int, string>();

                    while (reader.Read())
                    {
                        int idFranjaHoraria = reader.GetInt32("idFranjaHoraria");
                        string horario = reader.GetString("Horario");
                        sobreturnos.Add(idFranjaHoraria, horario);
                    }

                    if (sobreturnos.Count == 0)
                    {
                        MessageBox.Show("No hay sobreturnos disponibles reservados.");
                        cbSobreturno.Enabled = false;
                        btnAgendarTurno.Enabled = false;
                    }
                    else
                    {
                        cbSobreturno.DataSource = new BindingSource(sobreturnos, null);
                        cbSobreturno.DisplayMember = "Value";
                        cbSobreturno.ValueMember = "Key";
                        cbSobreturno.Enabled = true;
                        btnAgendarTurno.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar sobreturnos: " + ex.Message);
                }
            }
        }





        private void AgendarTurno()
        {
            if (cbPaciente.SelectedItem == null || cbProfesional.SelectedItem == null || cbMetodoReserva.SelectedItem == null ||
                (!ckbSobreturno.Checked && cbHora.SelectedItem == null) || (ckbSobreturno.Checked && cbSobreturno.SelectedItem == null))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            int idPaciente = ((KeyValuePair<int, string>)cbPaciente.SelectedItem).Key;
            int idProfesional = ((KeyValuePair<int, string>)cbProfesional.SelectedItem).Key;
            int idFranjaHoraria;
            TimeSpan horaInicio;
            DateTime fechaSeleccionada = dtpFecha.Value.Date;
            string metodoReserva = cbMetodoReserva.SelectedValue.ToString();
            string estadoTurno = ckbSobreturno.Checked ? "Sobreturno" : "Programado";

            if (ckbSobreturno.Checked)
            {
                // Tomar la hora de cbSobreturno si está seleccionado como sobreturno
                idFranjaHoraria = ((KeyValuePair<int, string>)cbSobreturno.SelectedItem).Key;
                horaInicio = TimeSpan.Parse(((KeyValuePair<int, string>)cbSobreturno.SelectedItem).Value.Split('-')[0].Trim());
            }
            else
            {
                // Tomar la hora de cbHora si no es sobreturno
                idFranjaHoraria = ((KeyValuePair<int, string>)cbHora.SelectedItem).Key;
                horaInicio = TimeSpan.Parse(((KeyValuePair<int, string>)cbHora.SelectedItem).Value.Split('-')[0].Trim());
            }

            // Calcular 'horaAtencion' combinando la fecha y 'horaInicio'
            DateTime horaAtencion = fechaSeleccionada.Add(horaInicio);

            using (MySqlConnection conn = Conexion.GetInstancia().CrearConexion())
            {
                conn.Open();

                // Inicia una transacción para asegurar la integridad de la operación
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Inserta el turno con el estado adecuado (Sobreturno o Programado)
                    string insertTurno = @"
                INSERT INTO turnos (fecha, hora, estado, metodoReserva, modalidadPago, horaAcreditacion, horaAtencion, idPaciente, idProfesionalMedico, idFranjaHoraria)
                VALUES (@fecha, @hora, @estado, @metodoReserva, 'Por definir', NOW(), @horaAtencion, @idPaciente, @idProfesionalMedico, @idFranjaHoraria)";
                    MySqlCommand cmdTurno = new MySqlCommand(insertTurno, conn, transaction);
                    cmdTurno.Parameters.AddWithValue("@fecha", fechaSeleccionada);
                    cmdTurno.Parameters.AddWithValue("@hora", horaInicio);
                    cmdTurno.Parameters.AddWithValue("@estado", estadoTurno);
                    cmdTurno.Parameters.AddWithValue("@metodoReserva", metodoReserva);
                    cmdTurno.Parameters.AddWithValue("@horaAtencion", horaAtencion);
                    cmdTurno.Parameters.AddWithValue("@idPaciente", idPaciente);
                    cmdTurno.Parameters.AddWithValue("@idProfesionalMedico", idProfesional);
                    cmdTurno.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                    cmdTurno.ExecuteNonQuery();

                    if (ckbSobreturno.Checked)
                    {
                        // Si es un sobreturno, actualiza sobreturnoDisponible a 0 en franjas_horarias
                        string updateSobreturno = @"
                    UPDATE franjas_horarias 
                    SET sobreturnoDisponible = 0 
                    WHERE idFranjaHoraria = @idFranjaHoraria";
                        MySqlCommand cmdUpdateSobreturno = new MySqlCommand(updateSobreturno, conn, transaction);
                        cmdUpdateSobreturno.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                        cmdUpdateSobreturno.ExecuteNonQuery();
                    }
                    else
                    {
                        // Si es un turno normal, actualiza estaReservado a TRUE
                        string updateFranja = "UPDATE franjas_horarias SET estaReservado = TRUE WHERE idFranjaHoraria = @idFranjaHoraria";
                        MySqlCommand cmdUpdateFranja = new MySqlCommand(updateFranja, conn, transaction);
                        cmdUpdateFranja.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                        cmdUpdateFranja.ExecuteNonQuery();
                    }

                    // Confirma la transacción
                    transaction.Commit();
                    MessageBox.Show("Turno agendado correctamente.");

                    // Si se ha agendado un sobreturno, desmarcar y deshabilitar ckbSobreturno y cbSobreturno
                    if (ckbSobreturno.Checked)
                    {
                        ckbSobreturno.Checked = false;
                        cbSobreturno.Enabled = false;
                        lblHoraSobreturno.Enabled = false;
                        lblHora.Enabled = true;
                        cbHora.Enabled = true;
                    }

                    // Actualizar los horarios disponibles
                    LoadHorasDisponibles();
                }
                catch (Exception ex)
                {
                    // Revierte la transacción en caso de error
                    transaction.Rollback();
                    MessageBox.Show("Error al agendar el turno: " + ex.Message);
                }
            }
        }












        //FIN AGENDAR TURNO (PESTAÑA 1/5)


        //INICIO PESTAÑA CANCELAR TURNO (PESTAÑA 2/5)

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

                        // Verificar el estado actual del turno y obtener la franja horaria
                        string queryEstado = "SELECT estado, idFranjaHoraria FROM turnos WHERE idTurno = @turnoId";
                        MySqlCommand commandEstado = new MySqlCommand(queryEstado, conexion);
                        commandEstado.Parameters.AddWithValue("@turnoId", turnoId);

                        using (MySqlDataReader reader = commandEstado.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string estadoActual = reader.GetString("estado");
                                int idFranjaHoraria = reader.GetInt32("idFranjaHoraria");

                                // Proceder a cancelar el turno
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

                                    if (estadoActual == "Sobreturno")
                                    {
                                        // Si es un sobreturno, actualizar 'sobreturnoDisponible' a 1 en la franja horaria correspondiente
                                        string queryActualizarFranjaSobreturno = "UPDATE franjas_horarias SET sobreturnoDisponible = 1 WHERE idFranjaHoraria = @idFranjaHoraria";
                                        MySqlCommand cmdActualizarFranjaSobreturno = new MySqlCommand(queryActualizarFranjaSobreturno, conexion, transaction);
                                        cmdActualizarFranjaSobreturno.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                                        cmdActualizarFranjaSobreturno.ExecuteNonQuery();
                                    }
                                    else
                                    {
                                        // Si no es sobreturno, actualizar 'estaReservado' en la franja horaria
                                        string queryActualizarFranja = "UPDATE franjas_horarias SET estaReservado = FALSE WHERE idFranjaHoraria = @idFranjaHoraria";
                                        MySqlCommand cmdActualizarFranja = new MySqlCommand(queryActualizarFranja, conexion, transaction);
                                        cmdActualizarFranja.Parameters.AddWithValue("@idFranjaHoraria", idFranjaHoraria);
                                        cmdActualizarFranja.ExecuteNonQuery();
                                    }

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





        //FIN PESTAÑA CANCELAR TURNO (PESTAÑA 2/5)


        //INICIO PESTAÑA ACREDITAR TURNO (PESTAÑA 3/5)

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
                p.documentoIdentidad = @dni AND (t.estado = 'Programado' ||  t.estado = 'Sobreturno')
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


        //FIN PESTAÑA ACREDITAR TURNO (PESTAÑA 3/5)


        //INICIO PESTAÑA ATENCIÓN MEDICA (PESTAÑA 4/5)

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


        //FIN PESTAÑA ATENCIÓN MEDICA (PESTAÑA 4/5)


        //INICIO PESTAÑA LIQUIDACIONES (PESTAÑA 5/5)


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

        //FIN PESTAÑA LIQUIDACIONES (PESTAÑA 5/5)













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





        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarPorDNI();
        }

        private void btnAcreditarTurno_Click(object sender, EventArgs e)
        {
            AcreditarTurno();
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


        private void btnReload_Click(object sender, EventArgs e)
        {
            CargarTurnosAcreditar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            frmLogin loginForm = new frmLogin(); // Crea una instancia de frmLogin
            loginForm.Show(); // Muestra el formulario de login
            this.Hide(); // Oculta el formulario actual (frmPrincipal)
        }


        //ACTUALIZAR PESTAÑA AGENDA
        private void tcMenuPrincipal_EnterAgendarTurnos(object sender, EventArgs e)
        {
            LoadHorasDisponibles();
        }



    }
}
