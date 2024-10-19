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
            tcMenuPrincipal.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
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
            tcMenuPrincipal.Size = new Size(1129, 636);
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
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1121, 608);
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
            lblTituloCancelarTurno.Location = new Point(3, 41);
            lblTituloCancelarTurno.Name = "lblTituloCancelarTurno";
            lblTituloCancelarTurno.Size = new Size(224, 40);
            lblTituloCancelarTurno.TabIndex = 1;
            lblTituloCancelarTurno.Text = "Cancelar Turno";
            lblTituloCancelarTurno.Click += label1_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 655);
            Controls.Add(tcMenuPrincipal);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            tcMenuPrincipal.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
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
    }
}