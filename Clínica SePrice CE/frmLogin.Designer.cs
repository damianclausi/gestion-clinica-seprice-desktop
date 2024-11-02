namespace Clínica_SePrice_CE
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInfo2 = new Label();
            lblInfo = new Label();
            picLogin = new PictureBox();
            btnIngresar = new Button();
            txtPass = new TextBox();
            txtUsuario = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picLogin).BeginInit();
            SuspendLayout();
            // 
            // lblInfo2
            // 
            lblInfo2.AutoSize = true;
            lblInfo2.Location = new Point(139, 183);
            lblInfo2.Name = "lblInfo2";
            lblInfo2.Size = new Size(281, 15);
            lblInfo2.TabIndex = 13;
            lblInfo2.Text = "Usuario administrador: admin  -  Contraseña: admin";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(161, 157);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(249, 15);
            lblInfo.TabIndex = 12;
            lblInfo.Text = "Usuario médico: prueba  -  Contraseña:123456";
            // 
            // picLogin
            // 
            picLogin.BackgroundImageLayout = ImageLayout.Zoom;
            picLogin.Image = Properties.Resources.login;
            picLogin.InitialImage = null;
            picLogin.Location = new Point(31, 25);
            picLogin.Name = "picLogin";
            picLogin.Size = new Size(131, 129);
            picLogin.SizeMode = PictureBoxSizeMode.Zoom;
            picLogin.TabIndex = 11;
            picLogin.TabStop = false;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(202, 225);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(75, 23);
            btnIngresar.TabIndex = 10;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(212, 109);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(137, 23);
            txtPass.TabIndex = 9;
            txtPass.Text = "CONTRASEÑA";
            txtPass.TextChanged += txtPass_TextChanged;
            txtPass.KeyDown += txtPass_KeyDown;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(212, 57);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(137, 23);
            txtUsuario.TabIndex = 8;
            txtUsuario.Text = "USUARIO";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 283);
            Controls.Add(lblInfo2);
            Controls.Add(lblInfo);
            Controls.Add(picLogin);
            Controls.Add(btnIngresar);
            Controls.Add(txtPass);
            Controls.Add(txtUsuario);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)picLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInfo2;
        private Label lblInfo;
        private PictureBox picLogin;
        private Button btnIngresar;
        private TextBox txtPass;
        private TextBox txtUsuario;
    }
}
