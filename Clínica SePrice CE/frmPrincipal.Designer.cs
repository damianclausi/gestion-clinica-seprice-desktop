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
            dataGridView3 = new DataGridView();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            btnBuscarPaciente = new Button();
            txtNombre = new TextBox();
            lblBuscarPacienteDetalle = new Label();
            lblBuscarPaciente = new Label();
            dataGridView2 = new DataGridView();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            lblPacientes = new Label();
            lblAtencionMedica = new Label();
            tabPage5 = new TabPage();
            btnLiquidaciones = new Button();
            dataGridView4 = new DataGridView();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
            label1 = new Label();
            tcMenuPrincipal.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCancelarTurno).BeginInit();
            tabPage3.SuspendLayout();
            groupBoxPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAcreditarTurno).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            SuspendLayout();
            // 
            // tcMenuPrincipal
            // 
            tcMenuPrincipal.Controls.Add(tabPage1);
            tcMenuPrincipal.Controls.Add(tabPage2);
            tcMenuPrincipal.Controls.Add(tabPage3);
            tcMenuPrincipal.Controls.Add(tabPage4);
            tcMenuPrincipal.Controls.Add(tabPage5);
            tcMenuPrincipal.Location = new Point(22, 12);
            tcMenuPrincipal.Name = "tcMenuPrincipal";
            tcMenuPrincipal.SelectedIndex = 0;
            tcMenuPrincipal.Size = new Size(1045, 701);
            tcMenuPrincipal.TabIndex = 16;
            // 
            // tabPage1
            // 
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
            tabPage1.Size = new Size(1037, 673);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Agendar Turno";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnAgendarTurno
            // 
            btnAgendarTurno.Location = new Point(47, 497);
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
            cbMetodoReserva.Location = new Point(47, 452);
            cbMetodoReserva.Name = "cbMetodoReserva";
            cbMetodoReserva.Size = new Size(121, 23);
            cbMetodoReserva.TabIndex = 12;
            // 
            // cbHora
            // 
            cbHora.FormattingEnabled = true;
            cbHora.Location = new Point(47, 374);
            cbHora.Name = "cbHora";
            cbHora.Size = new Size(121, 23);
            cbHora.TabIndex = 11;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(43, 303);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 10;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(41, 347);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(33, 15);
            lblHora.TabIndex = 9;
            lblHora.Text = "Hora";
            // 
            // lblMetodoReserva
            // 
            lblMetodoReserva.AutoSize = true;
            lblMetodoReserva.Location = new Point(47, 421);
            lblMetodoReserva.Name = "lblMetodoReserva";
            lblMetodoReserva.Size = new Size(108, 15);
            lblMetodoReserva.TabIndex = 8;
            lblMetodoReserva.Text = "Metodo de Reserva";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(41, 279);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 7;
            lblFecha.Text = "Fecha";
            // 
            // cbProfesional
            // 
            cbProfesional.FormattingEnabled = true;
            cbProfesional.Location = new Point(41, 230);
            cbProfesional.Name = "cbProfesional";
            cbProfesional.Size = new Size(121, 23);
            cbProfesional.TabIndex = 6;
            // 
            // lblProfesional
            // 
            lblProfesional.AutoSize = true;
            lblProfesional.Location = new Point(41, 212);
            lblProfesional.Name = "lblProfesional";
            lblProfesional.Size = new Size(66, 15);
            lblProfesional.TabIndex = 5;
            lblProfesional.Text = "Profesional";
            // 
            // cbEspecialidad
            // 
            cbEspecialidad.FormattingEnabled = true;
            cbEspecialidad.Location = new Point(41, 169);
            cbEspecialidad.Name = "cbEspecialidad";
            cbEspecialidad.Size = new Size(121, 23);
            cbEspecialidad.TabIndex = 4;
            // 
            // lblEspecielidad
            // 
            lblEspecielidad.AutoSize = true;
            lblEspecielidad.Location = new Point(41, 151);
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
            tabPage2.Size = new Size(1037, 673);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cancelar Turno";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtIdCancelarTurno
            // 
            txtIdCancelarTurno.ForeColor = SystemColors.WindowFrame;
            txtIdCancelarTurno.Location = new Point(137, 589);
            txtIdCancelarTurno.Name = "txtIdCancelarTurno";
            txtIdCancelarTurno.Size = new Size(141, 23);
            txtIdCancelarTurno.TabIndex = 4;
            txtIdCancelarTurno.Text = "Ingrese número de id";
            txtIdCancelarTurno.Enter += txtIdCancelarTurno_Enter;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Location = new Point(17, 589);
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
            dgvCancelarTurno.Size = new Size(985, 447);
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
            tabPage3.Size = new Size(1037, 673);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Acreditar Turno";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBoxPago
            // 
            groupBoxPago.Controls.Add(lblMonto);
            groupBoxPago.Controls.Add(btnCancelar);
            groupBoxPago.Controls.Add(txtMonto);
            groupBoxPago.Controls.Add(btnAcreditarTurno);
            groupBoxPago.Controls.Add(lblMetodoPago);
            groupBoxPago.Controls.Add(cbMetodoPago);
            groupBoxPago.Location = new Point(437, 374);
            groupBoxPago.Name = "groupBoxPago";
            groupBoxPago.Size = new Size(569, 272);
            groupBoxPago.TabIndex = 22;
            groupBoxPago.TabStop = false;
            groupBoxPago.Text = "Pago";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(281, 30);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(43, 15);
            lblMonto.TabIndex = 11;
            lblMonto.Text = "Monto";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(281, 126);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 32);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(281, 65);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(206, 23);
            txtMonto.TabIndex = 17;
            // 
            // btnAcreditarTurno
            // 
            btnAcreditarTurno.Location = new Point(54, 126);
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
            lblMetodoPago.Location = new Point(54, 32);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(95, 15);
            lblMetodoPago.TabIndex = 13;
            lblMetodoPago.Text = "Metodo de Pago";
            // 
            // cbMetodoPago
            // 
            cbMetodoPago.FormattingEnabled = true;
            cbMetodoPago.Location = new Point(54, 65);
            cbMetodoPago.Name = "cbMetodoPago";
            cbMetodoPago.Size = new Size(194, 23);
            cbMetodoPago.TabIndex = 16;
            // 
            // lblTurnosPaciente
            // 
            lblTurnosPaciente.AutoSize = true;
            lblTurnosPaciente.Location = new Point(31, 473);
            lblTurnosPaciente.Name = "lblTurnosPaciente";
            lblTurnosPaciente.Size = new Size(162, 15);
            lblTurnosPaciente.TabIndex = 21;
            lblTurnosPaciente.Text = "Seleccionar Turno a Acreditar";
            // 
            // cbTurnos
            // 
            cbTurnos.FormattingEnabled = true;
            cbTurnos.Location = new Point(31, 500);
            cbTurnos.Name = "cbTurnos";
            cbTurnos.Size = new Size(323, 23);
            cbTurnos.TabIndex = 20;
            cbTurnos.SelectedIndexChanged += cbTurnos_SelectedIndexChanged;
            // 
            // lblRegistrarPago
            // 
            lblRegistrarPago.AutoSize = true;
            lblRegistrarPago.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblRegistrarPago.Location = new Point(29, 374);
            lblRegistrarPago.Name = "lblRegistrarPago";
            lblRegistrarPago.Size = new Size(155, 30);
            lblRegistrarPago.TabIndex = 8;
            lblRegistrarPago.Text = "Registrar Pago";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(279, 430);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscarDNI
            // 
            txtBuscarDNI.Location = new Point(29, 431);
            txtBuscarDNI.Name = "txtBuscarDNI";
            txtBuscarDNI.Size = new Size(228, 23);
            txtBuscarDNI.TabIndex = 6;
            // 
            // lblTituloBusqueda
            // 
            lblTituloBusqueda.AutoSize = true;
            lblTituloBusqueda.Location = new Point(29, 413);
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
            dgvAcreditarTurno.Size = new Size(981, 280);
            dgvAcreditarTurno.TabIndex = 4;
            dgvAcreditarTurno.CellContentClick += dataGridView1_CellContentClick;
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
            tabPage4.Controls.Add(dataGridView3);
            tabPage4.Controls.Add(btnBuscarPaciente);
            tabPage4.Controls.Add(txtNombre);
            tabPage4.Controls.Add(lblBuscarPacienteDetalle);
            tabPage4.Controls.Add(lblBuscarPaciente);
            tabPage4.Controls.Add(dataGridView2);
            tabPage4.Controls.Add(lblPacientes);
            tabPage4.Controls.Add(lblAtencionMedica);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1037, 673);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Atencion Medica";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, dataGridViewTextBoxColumn17 });
            dataGridView3.Location = new Point(35, 559);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowTemplate.Height = 25;
            dataGridView3.Size = new Size(981, 246);
            dataGridView3.TabIndex = 11;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.HeaderText = "ID";
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.HeaderText = "Hora Acreditacion";
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.HeaderText = "Paciente";
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.HeaderText = "Obra Social";
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.HeaderText = "Accciones";
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            // 
            // btnBuscarPaciente
            // 
            btnBuscarPaciente.Location = new Point(35, 559);
            btnBuscarPaciente.Name = "btnBuscarPaciente";
            btnBuscarPaciente.Size = new Size(75, 23);
            btnBuscarPaciente.TabIndex = 10;
            btnBuscarPaciente.Text = "Buscar";
            btnBuscarPaciente.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(35, 530);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 9;
            // 
            // lblBuscarPacienteDetalle
            // 
            lblBuscarPacienteDetalle.AutoSize = true;
            lblBuscarPacienteDetalle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblBuscarPacienteDetalle.Location = new Point(35, 506);
            lblBuscarPacienteDetalle.Name = "lblBuscarPacienteDetalle";
            lblBuscarPacienteDetalle.Size = new Size(174, 21);
            lblBuscarPacienteDetalle.TabIndex = 8;
            lblBuscarPacienteDetalle.Text = "CORREGIR GRID VIEW";
            // 
            // lblBuscarPaciente
            // 
            lblBuscarPaciente.AutoSize = true;
            lblBuscarPaciente.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblBuscarPaciente.Location = new Point(35, 460);
            lblBuscarPaciente.Name = "lblBuscarPaciente";
            lblBuscarPaciente.Size = new Size(165, 30);
            lblBuscarPaciente.TabIndex = 7;
            lblBuscarPaciente.Text = "Buscar Paciente";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn14 });
            dataGridView2.Location = new Point(35, 153);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowTemplate.Height = 25;
            dataGridView2.Size = new Size(981, 280);
            dataGridView2.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "ID";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Hora Acreditacion";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "Paciente";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.HeaderText = "Obra Social";
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.HeaderText = "Accciones";
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            // 
            // lblPacientes
            // 
            lblPacientes.AutoSize = true;
            lblPacientes.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblPacientes.Location = new Point(35, 88);
            lblPacientes.Name = "lblPacientes";
            lblPacientes.Size = new Size(276, 30);
            lblPacientes.TabIndex = 5;
            lblPacientes.Text = "Pacientes en sala de espera";
            // 
            // lblAtencionMedica
            // 
            lblAtencionMedica.AutoSize = true;
            lblAtencionMedica.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblAtencionMedica.Location = new Point(35, 22);
            lblAtencionMedica.Name = "lblAtencionMedica";
            lblAtencionMedica.Size = new Size(247, 40);
            lblAtencionMedica.TabIndex = 4;
            lblAtencionMedica.Text = "Atencion Medica";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(btnLiquidaciones);
            tabPage5.Controls.Add(dataGridView4);
            tabPage5.Controls.Add(label1);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(1037, 673);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Liquidaciones";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // btnLiquidaciones
            // 
            btnLiquidaciones.Location = new Point(20, 391);
            btnLiquidaciones.Name = "btnLiquidaciones";
            btnLiquidaciones.Size = new Size(163, 54);
            btnLiquidaciones.TabIndex = 9;
            btnLiquidaciones.Text = "Generar Liquidaciones";
            btnLiquidaciones.UseVisualStyleBackColor = true;
            // 
            // dataGridView4
            // 
            dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView4.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn21, dataGridViewTextBoxColumn22 });
            dataGridView4.Location = new Point(17, 96);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.RowTemplate.Height = 25;
            dataGridView4.Size = new Size(981, 280);
            dataGridView4.TabIndex = 8;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.HeaderText = "ID";
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.HeaderText = "Hora Acreditacion";
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.HeaderText = "Paciente";
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.HeaderText = "Obra Social";
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.HeaderText = "Accciones";
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(17, 31);
            label1.Name = "label1";
            label1.Size = new Size(362, 30);
            label1.TabIndex = 7;
            label1.Text = "CORREGIR DE ACUERDO A PAGINA";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1079, 754);
            Controls.Add(tcMenuPrincipal);
            Name = "frmPrincipal";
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
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            ResumeLayout(false);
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
        private DataGridView dataGridView2;
        private Label lblPacientes;
        private Label lblAtencionMedica;
        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private Button btnBuscarPaciente;
        private TextBox txtNombre;
        private Label lblBuscarPacienteDetalle;
        private Label lblBuscarPaciente;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridView dataGridView4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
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
    }
}