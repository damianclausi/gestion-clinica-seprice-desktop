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
            comboBox2 = new ComboBox();
            lblProfesional = new Label();
            comboBox1 = new ComboBox();
            lblEspecielidad = new Label();
            cbPaciente = new ComboBox();
            lblPaciente = new Label();
            lblTituloAgendarNuevoTurno = new Label();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            lblTituloCancelarTurno = new Label();
            dgvCancelarTurno = new DataGridView();
            cId = new DataGridViewTextBoxColumn();
            cFecha = new DataGridViewTextBoxColumn();
            cHora = new DataGridViewTextBoxColumn();
            cPaciente = new DataGridViewTextBoxColumn();
            cProfesional = new DataGridViewTextBoxColumn();
            cEstado = new DataGridViewTextBoxColumn();
            cAcciones = new DataGridViewTextBoxColumn();
            dataGridView1 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            lblAcreditarTurno = new Label();
            lblTituloBusqueda = new Label();
            tbBuscarPorDocumento = new TextBox();
            btnBuscar = new Button();
            lblRegistrarPago = new Label();
            lblModalidadPago = new Label();
            lblMonto = new Label();
            lblMetodoPago = new Label();
            cbModalidadPago = new ComboBox();
            comboBox5 = new ComboBox();
            textBox1 = new TextBox();
            btnRegistrarPago = new Button();
            btnCancelar = new Button();
            tcMenuPrincipal.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCancelarTurno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            tcMenuPrincipal.Size = new Size(1129, 739);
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
            tabPage1.Controls.Add(comboBox2);
            tabPage1.Controls.Add(lblProfesional);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Controls.Add(lblEspecielidad);
            tabPage1.Controls.Add(cbPaciente);
            tabPage1.Controls.Add(lblPaciente);
            tabPage1.Controls.Add(lblTituloAgendarNuevoTurno);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1121, 608);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Agendar Turno";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // btnAgendarTurno
            // 
            btnAgendarTurno.Location = new Point(47, 497);
            btnAgendarTurno.Name = "btnAgendarTurno";
            btnAgendarTurno.Size = new Size(121, 43);
            btnAgendarTurno.TabIndex = 13;
            btnAgendarTurno.Text = "Agendar Turno";
            btnAgendarTurno.UseVisualStyleBackColor = true;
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
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(41, 230);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 6;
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
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(41, 169);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 4;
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
            tabPage2.Controls.Add(dgvCancelarTurno);
            tabPage2.Controls.Add(lblTituloCancelarTurno);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1121, 608);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cancelar Turno";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btnCancelar);
            tabPage3.Controls.Add(btnRegistrarPago);
            tabPage3.Controls.Add(textBox1);
            tabPage3.Controls.Add(comboBox5);
            tabPage3.Controls.Add(cbModalidadPago);
            tabPage3.Controls.Add(lblMetodoPago);
            tabPage3.Controls.Add(lblMonto);
            tabPage3.Controls.Add(lblModalidadPago);
            tabPage3.Controls.Add(lblRegistrarPago);
            tabPage3.Controls.Add(btnBuscar);
            tabPage3.Controls.Add(tbBuscarPorDocumento);
            tabPage3.Controls.Add(lblTituloBusqueda);
            tabPage3.Controls.Add(dataGridView1);
            tabPage3.Controls.Add(lblAcreditarTurno);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1121, 711);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Acreditar Turno";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1121, 608);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Atencion Medica";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(1121, 608);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Liquidaciones";
            tabPage5.UseVisualStyleBackColor = true;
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
            lblTituloCancelarTurno.Click += label1_Click;
            // 
            // dgvCancelarTurno
            // 
            dgvCancelarTurno.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCancelarTurno.Columns.AddRange(new DataGridViewColumn[] { cId, cFecha, cHora, cPaciente, cProfesional, cEstado, cAcciones });
            dgvCancelarTurno.Location = new Point(6, 93);
            dgvCancelarTurno.Name = "dgvCancelarTurno";
            dgvCancelarTurno.RowTemplate.Height = 25;
            dgvCancelarTurno.Size = new Size(981, 462);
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
            // cAcciones
            // 
            cAcciones.HeaderText = "Accciones";
            cAcciones.Name = "cAcciones";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            dataGridView1.Location = new Point(29, 150);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(981, 280);
            dataGridView1.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Fecha";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Hora";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Paciente";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Profesional";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Estado";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Accciones";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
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
            // lblTituloBusqueda
            // 
            lblTituloBusqueda.AutoSize = true;
            lblTituloBusqueda.Location = new Point(29, 44);
            lblTituloBusqueda.Name = "lblTituloBusqueda";
            lblTituloBusqueda.Size = new Size(198, 15);
            lblTituloBusqueda.TabIndex = 5;
            lblTituloBusqueda.Text = "Buscar por Documento de Identidad";
            // 
            // tbBuscarPorDocumento
            // 
            tbBuscarPorDocumento.Location = new Point(29, 62);
            tbBuscarPorDocumento.Name = "tbBuscarPorDocumento";
            tbBuscarPorDocumento.Size = new Size(228, 23);
            tbBuscarPorDocumento.TabIndex = 6;
            tbBuscarPorDocumento.TextChanged += textBox1_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(29, 104);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // lblRegistrarPago
            // 
            lblRegistrarPago.AutoSize = true;
            lblRegistrarPago.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblRegistrarPago.Location = new Point(33, 447);
            lblRegistrarPago.Name = "lblRegistrarPago";
            lblRegistrarPago.Size = new Size(155, 30);
            lblRegistrarPago.TabIndex = 8;
            lblRegistrarPago.Text = "Registrar Pago";
            // 
            // lblModalidadPago
            // 
            lblModalidadPago.AutoSize = true;
            lblModalidadPago.Location = new Point(33, 492);
            lblModalidadPago.Name = "lblModalidadPago";
            lblModalidadPago.Size = new Size(110, 15);
            lblModalidadPago.TabIndex = 9;
            lblModalidadPago.Text = "Modalidad de Pago";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(34, 559);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(43, 15);
            lblMonto.TabIndex = 11;
            lblMonto.Text = "Monto";
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(34, 622);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(95, 15);
            lblMetodoPago.TabIndex = 13;
            lblMetodoPago.Text = "Metodo de Pago";
            // 
            // cbModalidadPago
            // 
            cbModalidadPago.FormattingEnabled = true;
            cbModalidadPago.Location = new Point(37, 518);
            cbModalidadPago.Name = "cbModalidadPago";
            cbModalidadPago.Size = new Size(194, 23);
            cbModalidadPago.TabIndex = 14;
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Location = new Point(33, 649);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(194, 23);
            comboBox5.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(33, 587);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 23);
            textBox1.TabIndex = 17;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(33, 682);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(75, 23);
            btnRegistrarPago.TabIndex = 18;
            btnRegistrarPago.Text = "Registrar Pago y Acreditar";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(152, 682);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 763);
            Controls.Add(tcMenuPrincipal);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            tcMenuPrincipal.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCancelarTurno).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
        private ComboBox comboBox2;
        private Label lblProfesional;
        private ComboBox comboBox1;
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
        private DataGridViewTextBoxColumn cId;
        private DataGridViewTextBoxColumn cFecha;
        private DataGridViewTextBoxColumn cHora;
        private DataGridViewTextBoxColumn cPaciente;
        private DataGridViewTextBoxColumn cProfesional;
        private DataGridViewTextBoxColumn cEstado;
        private DataGridViewTextBoxColumn cAcciones;
        private TextBox tbBuscarPorDocumento;
        private Label lblTituloBusqueda;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private Label lblAcreditarTurno;
        private Label lblModalidadPago;
        private Label lblRegistrarPago;
        private Button btnBuscar;
        private TextBox textBox1;
        private ComboBox comboBox5;
        private ComboBox cbModalidadPago;
        private Label lblMetodoPago;
        private Label lblMonto;
        private Button btnCancelar;
        private Button btnRegistrarPago;
    }
}