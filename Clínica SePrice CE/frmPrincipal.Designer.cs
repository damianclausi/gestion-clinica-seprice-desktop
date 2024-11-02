namespace Clínica_SePrice_CE
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tcMenuPrincipal = new TabControl();
            tabPage1 = new TabPage();
            lblHoraSobreturno = new Label();
            cbSobreturno = new ComboBox();
            ckbSobreturno = new CheckBox();
            lblSobreturno = new Label();
            btnAgendarTurno = new Button();
            cbMetodoReserva = new ComboBox();
            cbHora = new ComboBox();
            dtpFecha = new DateTimePicker();
            lblHora = new Label();
            lblMetodoReserva = new Label();
            lblFecha = new Label();
            cbProfesional = new ComboBox();
            lblProfesional = new Label();
            cbEspecialidad = new ComboBox();
            lblEspecielidad = new Label();
            cbPaciente = new ComboBox();
            lblPaciente = new Label();
            lblTituloAgendarNuevoTurno = new Label();
            tabPage2 = new TabPage();
            txtIdCancelarTurno = new TextBox();
            btnCancelarTurno = new Button();
            dgvCancelarTurno = new DataGridView();
            cId = new DataGridViewTextBoxColumn();
            cFecha = new DataGridViewTextBoxColumn();
            cHora = new DataGridViewTextBoxColumn();
            cPaciente = new DataGridViewTextBoxColumn();
            cProfesional = new DataGridViewTextBoxColumn();
            cEstado = new DataGridViewTextBoxColumn();
            lblTituloCancelarTurno = new Label();
            tabPage3 = new TabPage();
            btnReload = new Button();
            groupBoxPago = new GroupBox();
            lblMonto = new Label();
            btnCancelar = new Button();
            txtMonto = new TextBox();
            btnAcreditarTurno = new Button();
            lblMetodoPago = new Label();
            cbMetodoPago = new ComboBox();
            lblTurnosPaciente = new Label();
            cbTurnos = new ComboBox();
            lblRegistrarPago = new Label();
            btnBuscar = new Button();
            txtBuscarDNI = new TextBox();
            lblTituloBusqueda = new Label();
            dgvAcreditarTurno = new DataGridView();
            cIdAcreditarTurno = new DataGridViewTextBoxColumn();
            cIdAcreditarPaciente = new DataGridViewTextBoxColumn();
            cIdAcreditarDNI = new DataGridViewTextBoxColumn();
            cIdAcreditarFecha = new DataGridViewTextBoxColumn();
            cIdAcreditarHora = new DataGridViewTextBoxColumn();
            cIdAcreditarProfesional = new DataGridViewTextBoxColumn();
            cIdAcreditarEstado = new DataGridViewTextBoxColumn();
            lblAcreditarTurno = new Label();
            tabPage4 = new TabPage();
            btnGuardarCambiosHistoriaClinica = new Button();
            btnEditarHistoriaClinica = new Button();
            cbPacientesEnEspera = new ComboBox();
            txtHistoriaClinica = new TextBox();
            txtBuscarDNIHistoriaClinica = new TextBox();
            btnAtenderPaciente = new Button();
            btnBuscarPaciente = new Button();
            lblBuscarHistoriaClinica = new Label();
            lblHistoriaClinica = new Label();
            dgvPacientesEnEspera = new DataGridView();
            cAtencionMedicaPaciente = new DataGridViewTextBoxColumn();
            cAtencionMedicaDNI = new DataGridViewTextBoxColumn();
            cAtencionMedicaHoraAcreditacion = new DataGridViewTextBoxColumn();
            cAtencionMedicaObraSocial = new DataGridViewTextBoxColumn();
            lblPacientes = new Label();
            lblAtencionMedica = new Label();
            tabPage5 = new TabPage();
            lblMes = new Label();
            lblAnio = new Label();
            comboBoxMonth = new ComboBox();
            comboBoxYear = new ComboBox();
            btnLiquidaciones = new Button();
            dataGridViewLiquidaciones = new DataGridView();
            cLiquidacionesHonorariosID = new DataGridViewTextBoxColumn();
            cLiquidacionesHonorariosProfesional = new DataGridViewTextBoxColumn();
            cLiquidacionesHonorariosFechaInicio = new DataGridViewTextBoxColumn();
            cLiquidacionesHonorariosFechaFin = new DataGridViewTextBoxColumn();
            cLiquidacionesHonorariosNumeroDePacientes = new DataGridViewTextBoxColumn();
            cLiquidacionesHonorariosMontoFinal = new DataGridViewTextBoxColumn();
            label1 = new Label();
            lblIngreso = new Label();
            btnLogOut = new Button();
            btnImprimirComprobante = new Button();
            tcMenuPrincipal.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCancelarTurno).BeginInit();
            tabPage3.SuspendLayout();
            groupBoxPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAcreditarTurno).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientesEnEspera).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLiquidaciones).BeginInit();
            SuspendLayout();
            // 
            // tcMenuPrincipal
            // 
            tcMenuPrincipal.Controls.Add(tabPage1);
            tcMenuPrincipal.Controls.Add(tabPage2);
            tcMenuPrincipal.Controls.Add(tabPage3);
            tcMenuPrincipal.Controls.Add(tabPage4);
            tcMenuPrincipal.Controls.Add(tabPage5);
            tcMenuPrincipal.Location = new Point(12, 36);
            tcMenuPrincipal.Name = "tcMenuPrincipal";
            tcMenuPrincipal.SelectedIndex = 0;
            tcMenuPrincipal.Size = new Size(830, 546);
            tcMenuPrincipal.TabIndex = 16;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblHoraSobreturno);
            tabPage1.Controls.Add(cbSobreturno);
            tabPage1.Controls.Add(ckbSobreturno);
            tabPage1.Controls.Add(lblSobreturno);
            tabPage1.Controls.Add(btnAgendarTurno);
            tabPage1.Controls.Add(cbMetodoReserva);
            tabPage1.Controls.Add(cbHora);
            tabPage1.Controls.Add(dtpFecha);
            tabPage1.Controls.Add(lblHora);
            tabPage1.Controls.Add(lblMetodoReserva);
            tabPage1.Controls.Add(lblFecha);
            tabPage1.Controls.Add(cbProfesional);
            tabPage1.Controls.Add(lblProfesional);
            tabPage1.Controls.Add(cbEspecialidad);
            tabPage1.Controls.Add(lblEspecielidad);
            tabPage1.Controls.Add(cbPaciente);
            tabPage1.Controls.Add(lblPaciente);
            tabPage1.Controls.Add(lblTituloAgendarNuevoTurno);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(822, 518);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Agendar Turno";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblHoraSobreturno
            // 
            lblHoraSobreturno.AutoSize = true;
            lblHoraSobreturno.Enabled = false;
            lblHoraSobreturno.Location = new Point(315, 330);
            lblHoraSobreturno.Name = "lblHoraSobreturno";
            lblHoraSobreturno.Size = new Size(33, 15);
            lblHoraSobreturno.TabIndex = 17;
            lblHoraSobreturno.Text = "Hora";
            // 
            // cbSobreturno
            // 
            cbSobreturno.Enabled = false;
            cbSobreturno.FormattingEnabled = true;
            cbSobreturno.Location = new Point(315, 359);
            cbSobreturno.Name = "cbSobreturno";
            cbSobreturno.Size = new Size(121, 23);
            cbSobreturno.TabIndex = 16;
            // 
            // ckbSobreturno
            // 
            ckbSobreturno.AutoSize = true;
            ckbSobreturno.Location = new Point(421, 305);
            ckbSobreturno.Name = "ckbSobreturno";
            ckbSobreturno.Size = new Size(15, 14);
            ckbSobreturno.TabIndex = 15;
            ckbSobreturno.UseVisualStyleBackColor = true;
            ckbSobreturno.CheckedChanged += ckbSobreturno_CheckedChanged;
            // 
            // lblSobreturno
            // 
            lblSobreturno.AutoSize = true;
            lblSobreturno.Location = new Point(315, 304);
            lblSobreturno.Name = "lblSobreturno";
            lblSobreturno.Size = new Size(91, 15);
            lblSobreturno.TabIndex = 14;
            lblSobreturno.Text = "Con Sobreturno";
            // 
            // btnAgendarTurno
            // 
            btnAgendarTurno.Location = new Point(315, 413);
            btnAgendarTurno.Name = "btnAgendarTurno";
            btnAgendarTurno.Size = new Size(121, 43);
            btnAgendarTurno.TabIndex = 13;
            btnAgendarTurno.Text = "Agendar Turno";
            btnAgendarTurno.UseVisualStyleBackColor = true;
            btnAgendarTurno.Click += btnAgendarTurno_Click;
            // 
            // cbMetodoReserva
            // 
            cbMetodoReserva.FormattingEnabled = true;
            cbMetodoReserva.Location = new Point(649, 247);
            cbMetodoReserva.Name = "cbMetodoReserva";
            cbMetodoReserva.Size = new Size(121, 23);
            cbMetodoReserva.TabIndex = 12;
            // 
            // cbHora
            // 
            cbHora.FormattingEnabled = true;
            cbHora.Location = new Point(315, 255);
            cbHora.Name = "cbHora";
            cbHora.Size = new Size(121, 23);
            cbHora.TabIndex = 11;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(41, 255);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 10;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(315, 237);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(33, 15);
            lblHora.TabIndex = 9;
            lblHora.Text = "Hora";
            // 
            // lblMetodoReserva
            // 
            lblMetodoReserva.AutoSize = true;
            lblMetodoReserva.Location = new Point(649, 226);
            lblMetodoReserva.Name = "lblMetodoReserva";
            lblMetodoReserva.Size = new Size(108, 15);
            lblMetodoReserva.TabIndex = 8;
            lblMetodoReserva.Text = "Método de Reserva";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(41, 237);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 7;
            lblFecha.Text = "Fecha";
            // 
            // cbProfesional
            // 
            cbProfesional.FormattingEnabled = true;
            cbProfesional.Location = new Point(649, 102);
            cbProfesional.Name = "cbProfesional";
            cbProfesional.Size = new Size(121, 23);
            cbProfesional.TabIndex = 6;
            // 
            // lblProfesional
            // 
            lblProfesional.AutoSize = true;
            lblProfesional.Location = new Point(649, 84);
            lblProfesional.Name = "lblProfesional";
            lblProfesional.Size = new Size(66, 15);
            lblProfesional.TabIndex = 5;
            lblProfesional.Text = "Profesional";
            // 
            // cbEspecialidad
            // 
            cbEspecialidad.FormattingEnabled = true;
            cbEspecialidad.Location = new Point(315, 102);
            cbEspecialidad.Name = "cbEspecialidad";
            cbEspecialidad.Size = new Size(121, 23);
            cbEspecialidad.TabIndex = 4;
            // 
            // lblEspecielidad
            // 
            lblEspecielidad.AutoSize = true;
            lblEspecielidad.Location = new Point(315, 84);
            lblEspecielidad.Name = "lblEspecielidad";
            lblEspecielidad.Size = new Size(72, 15);
            lblEspecielidad.TabIndex = 3;
            lblEspecielidad.Text = "Especialidad";
            // 
            // cbPaciente
            // 
            cbPaciente.FormattingEnabled = true;
            cbPaciente.Location = new Point(41, 102);
            cbPaciente.Name = "cbPaciente";
            cbPaciente.Size = new Size(121, 23);
            cbPaciente.TabIndex = 2;
            // 
            // lblPaciente
            // 
            lblPaciente.AutoSize = true;
            lblPaciente.Location = new Point(41, 84);
            lblPaciente.Name = "lblPaciente";
            lblPaciente.Size = new Size(52, 15);
            lblPaciente.TabIndex = 1;
            lblPaciente.Text = "Paciente";
            // 
            // lblTituloAgendarNuevoTurno
            // 
            lblTituloAgendarNuevoTurno.AutoSize = true;
            lblTituloAgendarNuevoTurno.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblTituloAgendarNuevoTurno.Location = new Point(41, 30);
            lblTituloAgendarNuevoTurno.Name = "lblTituloAgendarNuevoTurno";
            lblTituloAgendarNuevoTurno.Size = new Size(323, 40);
            lblTituloAgendarNuevoTurno.TabIndex = 0;
            lblTituloAgendarNuevoTurno.Text = "Agendar Nuevo Turno";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtIdCancelarTurno);
            tabPage2.Controls.Add(btnCancelarTurno);
            tabPage2.Controls.Add(dgvCancelarTurno);
            tabPage2.Controls.Add(lblTituloCancelarTurno);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(822, 518);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cancelar Turno";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtIdCancelarTurno
            // 
            txtIdCancelarTurno.ForeColor = SystemColors.WindowFrame;
            txtIdCancelarTurno.Location = new Point(19, 454);
            txtIdCancelarTurno.Name = "txtIdCancelarTurno";
            txtIdCancelarTurno.Size = new Size(141, 23);
            txtIdCancelarTurno.TabIndex = 4;
            txtIdCancelarTurno.Text = "Ingrese número de id";
            txtIdCancelarTurno.Enter += txtIdCancelarTurno_Enter;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Location = new Point(184, 454);
            btnCancelarTurno.Name = "btnCancelarTurno";
            btnCancelarTurno.Size = new Size(102, 23);
            btnCancelarTurno.TabIndex = 3;
            btnCancelarTurno.Text = "Cancelar turno";
            btnCancelarTurno.UseVisualStyleBackColor = true;
            btnCancelarTurno.Click += btnCancelarTurno_Click;
            // 
            // dgvCancelarTurno
            // 
            dgvCancelarTurno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCancelarTurno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCancelarTurno.Columns.AddRange(new DataGridViewColumn[] { cId, cFecha, cHora, cPaciente, cProfesional, cEstado });
            dgvCancelarTurno.Location = new Point(6, 93);
            dgvCancelarTurno.Name = "dgvCancelarTurno";
            dgvCancelarTurno.RowTemplate.Height = 25;
            dgvCancelarTurno.Size = new Size(762, 328);
            dgvCancelarTurno.TabIndex = 2;
            // 
            // cId
            // 
            cId.HeaderText = "ID";
            cId.Name = "cId";
            // 
            // cFecha
            // 
            cFecha.HeaderText = "Fecha";
            cFecha.Name = "cFecha";
            // 
            // cHora
            // 
            cHora.HeaderText = "Hora";
            cHora.Name = "cHora";
            // 
            // cPaciente
            // 
            cPaciente.HeaderText = "Paciente";
            cPaciente.Name = "cPaciente";
            // 
            // cProfesional
            // 
            cProfesional.HeaderText = "Profesional";
            cProfesional.Name = "cProfesional";
            // 
            // cEstado
            // 
            cEstado.HeaderText = "Estado";
            cEstado.Name = "cEstado";
            // 
            // lblTituloCancelarTurno
            // 
            lblTituloCancelarTurno.AutoSize = true;
            lblTituloCancelarTurno.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblTituloCancelarTurno.Location = new Point(6, 29);
            lblTituloCancelarTurno.Name = "lblTituloCancelarTurno";
            lblTituloCancelarTurno.Size = new Size(224, 40);
            lblTituloCancelarTurno.TabIndex = 1;
            lblTituloCancelarTurno.Text = "Cancelar Turno";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btnReload);
            tabPage3.Controls.Add(groupBoxPago);
            tabPage3.Controls.Add(lblTurnosPaciente);
            tabPage3.Controls.Add(cbTurnos);
            tabPage3.Controls.Add(lblRegistrarPago);
            tabPage3.Controls.Add(btnBuscar);
            tabPage3.Controls.Add(txtBuscarDNI);
            tabPage3.Controls.Add(lblTituloBusqueda);
            tabPage3.Controls.Add(dgvAcreditarTurno);
            tabPage3.Controls.Add(lblAcreditarTurno);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(822, 518);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Acreditar Turno";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnReload
            // 
            btnReload.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnReload.Location = new Point(337, 405);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(32, 23);
            btnReload.TabIndex = 23;
            btnReload.Text = "⟳";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // groupBoxPago
            // 
            groupBoxPago.Controls.Add(lblMonto);
            groupBoxPago.Controls.Add(btnCancelar);
            groupBoxPago.Controls.Add(txtMonto);
            groupBoxPago.Controls.Add(btnAcreditarTurno);
            groupBoxPago.Controls.Add(lblMetodoPago);
            groupBoxPago.Controls.Add(cbMetodoPago);
            groupBoxPago.Location = new Point(404, 349);
            groupBoxPago.Name = "groupBoxPago";
            groupBoxPago.Size = new Size(348, 155);
            groupBoxPago.TabIndex = 22;
            groupBoxPago.TabStop = false;
            groupBoxPago.Text = "Pago";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(201, 30);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(43, 15);
            lblMonto.TabIndex = 11;
            lblMonto.Text = "Monto";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(215, 111);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 32);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(201, 63);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(129, 23);
            txtMonto.TabIndex = 17;
            // 
            // btnAcreditarTurno
            // 
            btnAcreditarTurno.Location = new Point(72, 111);
            btnAcreditarTurno.Name = "btnAcreditarTurno";
            btnAcreditarTurno.Size = new Size(95, 32);
            btnAcreditarTurno.TabIndex = 18;
            btnAcreditarTurno.Text = "Acreditar turno";
            btnAcreditarTurno.UseVisualStyleBackColor = true;
            btnAcreditarTurno.Click += btnAcreditarTurno_Click;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(17, 30);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(95, 15);
            lblMetodoPago.TabIndex = 13;
            lblMetodoPago.Text = "Metodo de Pago";
            // 
            // cbMetodoPago
            // 
            cbMetodoPago.FormattingEnabled = true;
            cbMetodoPago.Location = new Point(17, 63);
            cbMetodoPago.Name = "cbMetodoPago";
            cbMetodoPago.Size = new Size(150, 23);
            cbMetodoPago.TabIndex = 16;
            // 
            // lblTurnosPaciente
            // 
            lblTurnosPaciente.AutoSize = true;
            lblTurnosPaciente.Location = new Point(29, 444);
            lblTurnosPaciente.Name = "lblTurnosPaciente";
            lblTurnosPaciente.Size = new Size(162, 15);
            lblTurnosPaciente.TabIndex = 21;
            lblTurnosPaciente.Text = "Seleccionar Turno a Acreditar";
            // 
            // cbTurnos
            // 
            cbTurnos.FormattingEnabled = true;
            cbTurnos.Location = new Point(33, 469);
            cbTurnos.Name = "cbTurnos";
            cbTurnos.Size = new Size(323, 23);
            cbTurnos.TabIndex = 20;
            cbTurnos.SelectedIndexChanged += cbTurnos_SelectedIndexChanged;
            // 
            // lblRegistrarPago
            // 
            lblRegistrarPago.AutoSize = true;
            lblRegistrarPago.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblRegistrarPago.Location = new Point(31, 349);
            lblRegistrarPago.Name = "lblRegistrarPago";
            lblRegistrarPago.Size = new Size(155, 30);
            lblRegistrarPago.TabIndex = 8;
            lblRegistrarPago.Text = "Registrar Pago";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(244, 405);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscarDNI
            // 
            txtBuscarDNI.Location = new Point(31, 406);
            txtBuscarDNI.Name = "txtBuscarDNI";
            txtBuscarDNI.Size = new Size(198, 23);
            txtBuscarDNI.TabIndex = 6;
            // 
            // lblTituloBusqueda
            // 
            lblTituloBusqueda.AutoSize = true;
            lblTituloBusqueda.Location = new Point(31, 388);
            lblTituloBusqueda.Name = "lblTituloBusqueda";
            lblTituloBusqueda.Size = new Size(198, 15);
            lblTituloBusqueda.TabIndex = 5;
            lblTituloBusqueda.Text = "Buscar por Documento de Identidad";
            // 
            // dgvAcreditarTurno
            // 
            dgvAcreditarTurno.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAcreditarTurno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAcreditarTurno.Columns.AddRange(new DataGridViewColumn[] { cIdAcreditarTurno, cIdAcreditarPaciente, cIdAcreditarDNI, cIdAcreditarFecha, cIdAcreditarHora, cIdAcreditarProfesional, cIdAcreditarEstado });
            dgvAcreditarTurno.Location = new Point(29, 58);
            dgvAcreditarTurno.Name = "dgvAcreditarTurno";
            dgvAcreditarTurno.RowTemplate.Height = 25;
            dgvAcreditarTurno.Size = new Size(732, 280);
            dgvAcreditarTurno.TabIndex = 4;
            // 
            // cIdAcreditarTurno
            // 
            cIdAcreditarTurno.HeaderText = "ID Turno";
            cIdAcreditarTurno.Name = "cIdAcreditarTurno";
            // 
            // cIdAcreditarPaciente
            // 
            cIdAcreditarPaciente.HeaderText = "Paciente";
            cIdAcreditarPaciente.Name = "cIdAcreditarPaciente";
            // 
            // cIdAcreditarDNI
            // 
            cIdAcreditarDNI.HeaderText = "DNI";
            cIdAcreditarDNI.Name = "cIdAcreditarDNI";
            // 
            // cIdAcreditarFecha
            // 
            cIdAcreditarFecha.HeaderText = "Fecha";
            cIdAcreditarFecha.Name = "cIdAcreditarFecha";
            // 
            // cIdAcreditarHora
            // 
            cIdAcreditarHora.HeaderText = "Hora";
            cIdAcreditarHora.Name = "cIdAcreditarHora";
            // 
            // cIdAcreditarProfesional
            // 
            cIdAcreditarProfesional.HeaderText = "Profesional";
            cIdAcreditarProfesional.Name = "cIdAcreditarProfesional";
            // 
            // cIdAcreditarEstado
            // 
            cIdAcreditarEstado.HeaderText = "Estado";
            cIdAcreditarEstado.Name = "cIdAcreditarEstado";
            // 
            // lblAcreditarTurno
            // 
            lblAcreditarTurno.AutoSize = true;
            lblAcreditarTurno.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblAcreditarTurno.Location = new Point(29, 3);
            lblAcreditarTurno.Name = "lblAcreditarTurno";
            lblAcreditarTurno.Size = new Size(233, 40);
            lblAcreditarTurno.TabIndex = 3;
            lblAcreditarTurno.Text = "Acreditar Turno";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(btnGuardarCambiosHistoriaClinica);
            tabPage4.Controls.Add(btnEditarHistoriaClinica);
            tabPage4.Controls.Add(cbPacientesEnEspera);
            tabPage4.Controls.Add(txtHistoriaClinica);
            tabPage4.Controls.Add(txtBuscarDNIHistoriaClinica);
            tabPage4.Controls.Add(btnAtenderPaciente);
            tabPage4.Controls.Add(btnBuscarPaciente);
            tabPage4.Controls.Add(lblBuscarHistoriaClinica);
            tabPage4.Controls.Add(lblHistoriaClinica);
            tabPage4.Controls.Add(dgvPacientesEnEspera);
            tabPage4.Controls.Add(lblPacientes);
            tabPage4.Controls.Add(lblAtencionMedica);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(822, 518);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Atencion Medica";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnGuardarCambiosHistoriaClinica
            // 
            btnGuardarCambiosHistoriaClinica.Location = new Point(697, 430);
            btnGuardarCambiosHistoriaClinica.Name = "btnGuardarCambiosHistoriaClinica";
            btnGuardarCambiosHistoriaClinica.Size = new Size(119, 30);
            btnGuardarCambiosHistoriaClinica.TabIndex = 17;
            btnGuardarCambiosHistoriaClinica.Text = "Guardar Cambios";
            btnGuardarCambiosHistoriaClinica.UseVisualStyleBackColor = true;
            btnGuardarCambiosHistoriaClinica.Click += btnGuardarCambiosHistoriaClinica_Click_1;
            // 
            // btnEditarHistoriaClinica
            // 
            btnEditarHistoriaClinica.Location = new Point(547, 430);
            btnEditarHistoriaClinica.Name = "btnEditarHistoriaClinica";
            btnEditarHistoriaClinica.Size = new Size(134, 30);
            btnEditarHistoriaClinica.TabIndex = 16;
            btnEditarHistoriaClinica.Text = "Editar Historia Clínica";
            btnEditarHistoriaClinica.UseVisualStyleBackColor = true;
            btnEditarHistoriaClinica.Click += btnEditarHistoriaClinica_Click_1;
            // 
            // cbPacientesEnEspera
            // 
            cbPacientesEnEspera.FormattingEnabled = true;
            cbPacientesEnEspera.Location = new Point(38, 396);
            cbPacientesEnEspera.Name = "cbPacientesEnEspera";
            cbPacientesEnEspera.Size = new Size(150, 23);
            cbPacientesEnEspera.TabIndex = 15;
            // 
            // txtHistoriaClinica
            // 
            txtHistoriaClinica.Location = new Point(574, 136);
            txtHistoriaClinica.Multiline = true;
            txtHistoriaClinica.Name = "txtHistoriaClinica";
            txtHistoriaClinica.Size = new Size(227, 217);
            txtHistoriaClinica.TabIndex = 14;
            // 
            // txtBuscarDNIHistoriaClinica
            // 
            txtBuscarDNIHistoriaClinica.ForeColor = SystemColors.WindowFrame;
            txtBuscarDNIHistoriaClinica.Location = new Point(531, 391);
            txtBuscarDNIHistoriaClinica.Name = "txtBuscarDNIHistoriaClinica";
            txtBuscarDNIHistoriaClinica.Size = new Size(150, 23);
            txtBuscarDNIHistoriaClinica.TabIndex = 13;
            txtBuscarDNIHistoriaClinica.Text = "Ingrese número de DNI";
            txtBuscarDNIHistoriaClinica.Enter += txtBuscarDNIHistoriaClinica_Enter;
            // 
            // btnAtenderPaciente
            // 
            btnAtenderPaciente.Location = new Point(212, 391);
            btnAtenderPaciente.Name = "btnAtenderPaciente";
            btnAtenderPaciente.Size = new Size(148, 30);
            btnAtenderPaciente.TabIndex = 12;
            btnAtenderPaciente.Text = "Atender Paciente";
            btnAtenderPaciente.UseVisualStyleBackColor = true;
            btnAtenderPaciente.Click += btnAtenderPaciente_Click;
            // 
            // btnBuscarPaciente
            // 
            btnBuscarPaciente.Location = new Point(702, 387);
            btnBuscarPaciente.Name = "btnBuscarPaciente";
            btnBuscarPaciente.Size = new Size(114, 32);
            btnBuscarPaciente.TabIndex = 10;
            btnBuscarPaciente.Text = "Buscar";
            btnBuscarPaciente.UseVisualStyleBackColor = true;
            btnBuscarPaciente.Click += btnBuscarPaciente_Click;
            // 
            // lblBuscarHistoriaClinica
            // 
            lblBuscarHistoriaClinica.AutoSize = true;
            lblBuscarHistoriaClinica.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblBuscarHistoriaClinica.Location = new Point(607, 356);
            lblBuscarHistoriaClinica.Name = "lblBuscarHistoriaClinica";
            lblBuscarHistoriaClinica.Size = new Size(180, 21);
            lblBuscarHistoriaClinica.TabIndex = 8;
            lblBuscarHistoriaClinica.Text = "Buscar Historia Clínica";
            // 
            // lblHistoriaClinica
            // 
            lblHistoriaClinica.AutoSize = true;
            lblHistoriaClinica.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblHistoriaClinica.Location = new Point(608, 89);
            lblHistoriaClinica.Name = "lblHistoriaClinica";
            lblHistoriaClinica.Size = new Size(161, 30);
            lblHistoriaClinica.TabIndex = 7;
            lblHistoriaClinica.Text = "Historia Clínica";
            // 
            // dgvPacientesEnEspera
            // 
            dgvPacientesEnEspera.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientesEnEspera.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientesEnEspera.Columns.AddRange(new DataGridViewColumn[] { cAtencionMedicaPaciente, cAtencionMedicaDNI, cAtencionMedicaHoraAcreditacion, cAtencionMedicaObraSocial });
            dgvPacientesEnEspera.Location = new Point(6, 136);
            dgvPacientesEnEspera.Name = "dgvPacientesEnEspera";
            dgvPacientesEnEspera.RowTemplate.Height = 25;
            dgvPacientesEnEspera.Size = new Size(544, 217);
            dgvPacientesEnEspera.TabIndex = 6;
            // 
            // cAtencionMedicaPaciente
            // 
            cAtencionMedicaPaciente.HeaderText = "Paciente";
            cAtencionMedicaPaciente.Name = "cAtencionMedicaPaciente";
            // 
            // cAtencionMedicaDNI
            // 
            cAtencionMedicaDNI.HeaderText = "DNI";
            cAtencionMedicaDNI.Name = "cAtencionMedicaDNI";
            // 
            // cAtencionMedicaHoraAcreditacion
            // 
            cAtencionMedicaHoraAcreditacion.HeaderText = "Hora Acreditación";
            cAtencionMedicaHoraAcreditacion.Name = "cAtencionMedicaHoraAcreditacion";
            // 
            // cAtencionMedicaObraSocial
            // 
            cAtencionMedicaObraSocial.HeaderText = "Obra Social";
            cAtencionMedicaObraSocial.Name = "cAtencionMedicaObraSocial";
            // 
            // lblPacientes
            // 
            lblPacientes.AutoSize = true;
            lblPacientes.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblPacientes.Location = new Point(6, 89);
            lblPacientes.Name = "lblPacientes";
            lblPacientes.Size = new Size(276, 30);
            lblPacientes.TabIndex = 5;
            lblPacientes.Text = "Pacientes en sala de espera";
            // 
            // lblAtencionMedica
            // 
            lblAtencionMedica.AutoSize = true;
            lblAtencionMedica.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblAtencionMedica.Location = new Point(6, 23);
            lblAtencionMedica.Name = "lblAtencionMedica";
            lblAtencionMedica.Size = new Size(247, 40);
            lblAtencionMedica.TabIndex = 4;
            lblAtencionMedica.Text = "Atención Médica";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(btnImprimirComprobante);
            tabPage5.Controls.Add(lblMes);
            tabPage5.Controls.Add(lblAnio);
            tabPage5.Controls.Add(comboBoxMonth);
            tabPage5.Controls.Add(comboBoxYear);
            tabPage5.Controls.Add(btnLiquidaciones);
            tabPage5.Controls.Add(dataGridViewLiquidaciones);
            tabPage5.Controls.Add(label1);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(822, 518);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Liquidaciones";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new Point(134, 395);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(29, 15);
            lblMes.TabIndex = 13;
            lblMes.Text = "Mes";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new Point(17, 395);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(29, 15);
            lblAnio.TabIndex = 12;
            lblAnio.Text = "Año";
            // 
            // comboBoxMonth
            // 
            comboBoxMonth.FormattingEnabled = true;
            comboBoxMonth.Location = new Point(134, 422);
            comboBoxMonth.Name = "comboBoxMonth";
            comboBoxMonth.Size = new Size(99, 23);
            comboBoxMonth.TabIndex = 11;
            // 
            // comboBoxYear
            // 
            comboBoxYear.FormattingEnabled = true;
            comboBoxYear.Location = new Point(17, 422);
            comboBoxYear.Name = "comboBoxYear";
            comboBoxYear.Size = new Size(93, 23);
            comboBoxYear.TabIndex = 10;
            // 
            // btnLiquidaciones
            // 
            btnLiquidaciones.Location = new Point(250, 395);
            btnLiquidaciones.Name = "btnLiquidaciones";
            btnLiquidaciones.Size = new Size(163, 54);
            btnLiquidaciones.TabIndex = 9;
            btnLiquidaciones.Text = "Generar Liquidaciones";
            btnLiquidaciones.UseVisualStyleBackColor = true;
            btnLiquidaciones.Click += btnLiquidaciones_Click;
            // 
            // dataGridViewLiquidaciones
            // 
            dataGridViewLiquidaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLiquidaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLiquidaciones.Columns.AddRange(new DataGridViewColumn[] { cLiquidacionesHonorariosID, cLiquidacionesHonorariosProfesional, cLiquidacionesHonorariosFechaInicio, cLiquidacionesHonorariosFechaFin, cLiquidacionesHonorariosNumeroDePacientes, cLiquidacionesHonorariosMontoFinal });
            dataGridViewLiquidaciones.Location = new Point(17, 96);
            dataGridViewLiquidaciones.Name = "dataGridViewLiquidaciones";
            dataGridViewLiquidaciones.RowTemplate.Height = 25;
            dataGridViewLiquidaciones.Size = new Size(725, 280);
            dataGridViewLiquidaciones.TabIndex = 8;
            // 
            // cLiquidacionesHonorariosID
            // 
            cLiquidacionesHonorariosID.HeaderText = "ID";
            cLiquidacionesHonorariosID.Name = "cLiquidacionesHonorariosID";
            // 
            // cLiquidacionesHonorariosProfesional
            // 
            cLiquidacionesHonorariosProfesional.HeaderText = "Profesional";
            cLiquidacionesHonorariosProfesional.Name = "cLiquidacionesHonorariosProfesional";
            // 
            // cLiquidacionesHonorariosFechaInicio
            // 
            cLiquidacionesHonorariosFechaInicio.HeaderText = "Fecha Inicio";
            cLiquidacionesHonorariosFechaInicio.Name = "cLiquidacionesHonorariosFechaInicio";
            // 
            // cLiquidacionesHonorariosFechaFin
            // 
            cLiquidacionesHonorariosFechaFin.HeaderText = "Fecha Fin";
            cLiquidacionesHonorariosFechaFin.Name = "cLiquidacionesHonorariosFechaFin";
            // 
            // cLiquidacionesHonorariosNumeroDePacientes
            // 
            cLiquidacionesHonorariosNumeroDePacientes.HeaderText = "Numero de Pacientes";
            cLiquidacionesHonorariosNumeroDePacientes.Name = "cLiquidacionesHonorariosNumeroDePacientes";
            // 
            // cLiquidacionesHonorariosMontoFinal
            // 
            cLiquidacionesHonorariosMontoFinal.HeaderText = "Monto Total $";
            cLiquidacionesHonorariosMontoFinal.Name = "cLiquidacionesHonorariosMontoFinal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(17, 31);
            label1.Name = "label1";
            label1.Size = new Size(294, 30);
            label1.TabIndex = 7;
            label1.Text = "Liquidaciones de Honorarios";
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new Point(665, 9);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(174, 15);
            lblIngreso.TabIndex = 17;
            lblIngreso.Text = "USUARIO: UsuarioPrueba (Tipo)";
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(740, 27);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(94, 29);
            btnLogOut.TabIndex = 18;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnSalir_Click;
            // 
            // btnImprimirComprobante
            // 
            btnImprimirComprobante.Location = new Point(289, 469);
            btnImprimirComprobante.Name = "btnImprimirComprobante";
            btnImprimirComprobante.Size = new Size(75, 23);
            btnImprimirComprobante.TabIndex = 14;
            btnImprimirComprobante.Text = "Imprimir";
            btnImprimirComprobante.UseVisualStyleBackColor = true;
            btnImprimirComprobante.Click += btnImprimirComprobante_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(853, 595);
            Controls.Add(btnLogOut);
            Controls.Add(lblIngreso);
            Controls.Add(tcMenuPrincipal);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinica SePrice - Consultorios Externos";
            Load += frmPrincipal_Load;
            tcMenuPrincipal.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCancelarTurno).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            groupBoxPago.ResumeLayout(false);
            groupBoxPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAcreditarTurno).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientesEnEspera).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLiquidaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion
        private TabControl tcMenuPrincipal;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label lblHora;
        private Label lblMetodoReserva;
        private Label lblFecha;
        private ComboBox cbProfesional;
        private Label lblProfesional;
        private ComboBox cbEspecialidad;
        private Label lblEspecielidad;
        private ComboBox cbPaciente;
        private Label lblPaciente;
        private Label lblTituloAgendarNuevoTurno;
        private Button btnAgendarTurno;
        private ComboBox cbMetodoReserva;
        private ComboBox cbHora;
        private DateTimePicker dtpFecha;
        private Label lblTituloCancelarTurno;
        private DataGridView dgvCancelarTurno;
        private TextBox txtBuscarDNI;
        private Label lblTituloBusqueda;
        private DataGridView dgvAcreditarTurno;
        private Label lblAcreditarTurno;
        private Label lblRegistrarPago;
        private Button btnBuscar;
        private TextBox txtMonto;
        private ComboBox cbMetodoPago;
        private Label lblMetodoPago;
        private Label lblMonto;
        private Button btnCancelar;
        private Button btnAcreditarTurno;
        private DataGridView dgvPacientesEnEspera;
        private Label lblPacientes;
        private Label lblAtencionMedica;
        private Button btnBuscarPaciente;
        private Label lblHistoriaClinica;
        private DataGridView dataGridViewLiquidaciones;
        private Label label1;
        private Button btnLiquidaciones;
        private TextBox txtIdCancelarTurno;
        private Button btnCancelarTurno;
        private DataGridViewTextBoxColumn cId;
        private DataGridViewTextBoxColumn cFecha;
        private DataGridViewTextBoxColumn cHora;
        private DataGridViewTextBoxColumn cPaciente;
        private DataGridViewTextBoxColumn cProfesional;
        private DataGridViewTextBoxColumn cEstado;
        private GroupBox groupBoxPago;
        private Label lblTurnosPaciente;
        private ComboBox cbTurnos;
        private DataGridViewTextBoxColumn cIdAcreditarTurno;
        private DataGridViewTextBoxColumn cIdAcreditarPaciente;
        private DataGridViewTextBoxColumn cIdAcreditarDNI;
        private DataGridViewTextBoxColumn cIdAcreditarFecha;
        private DataGridViewTextBoxColumn cIdAcreditarHora;
        private DataGridViewTextBoxColumn cIdAcreditarProfesional;
        private DataGridViewTextBoxColumn cIdAcreditarEstado;
        private Button btnAtenderPaciente;
        private TextBox txtBuscarDNIHistoriaClinica;
        private Label lblBuscarHistoriaClinica;
        private Button btnEditarHistoriaClinica;
        private ComboBox cbPacientesEnEspera;
        private TextBox txtHistoriaClinica;
        private Button btnGuardarCambiosHistoriaClinica;
        private Label lblMes;
        private Label lblAnio;
        private ComboBox comboBoxMonth;
        private ComboBox comboBoxYear;
        private DataGridViewTextBoxColumn cAtencionMedicaPaciente;
        private DataGridViewTextBoxColumn cAtencionMedicaDNI;
        private DataGridViewTextBoxColumn cAtencionMedicaHoraAcreditacion;
        private DataGridViewTextBoxColumn cAtencionMedicaObraSocial;
        private Button btnReload;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosID;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosProfesional;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosFechaInicio;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosFechaFin;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosNumeroDePacientes;
        private DataGridViewTextBoxColumn cLiquidacionesHonorariosMontoFinal;
        private Label lblIngreso;
        private CheckBox ckbSobreturno;
        private Label lblSobreturno;
        private Label lblHoraSobreturno;
        private ComboBox cbSobreturno;
        private Button btnLogOut;
        private Button btnImprimirComprobante;
    }
}