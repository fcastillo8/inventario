namespace SistemaInventario.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMain = new Panel();
            this.pnlLogin = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblUsuario = new Label();
            this.txtUsuario = new TextBox();
            this.lblContrasena = new Label();
            this.txtContrasena = new TextBox();
            this.btnIngresar = new Button();
            this.lblError = new Label();
            this.pnlMain.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.SuspendLayout();

            // pnlMain
            this.pnlMain.BackColor = Color.FromArgb(37, 99, 235);
            this.pnlMain.Dock = DockStyle.Fill;
            this.pnlMain.Controls.Add(this.pnlLogin);
            this.pnlMain.Name = "pnlMain";

            // pnlLogin
            this.pnlLogin.BackColor = Color.White;
            this.pnlLogin.Location = new Point(100, 80);
            this.pnlLogin.Size = new Size(400, 380);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Controls.Add(this.lblTitle);
            this.pnlLogin.Controls.Add(this.lblSubtitle);
            this.pnlLogin.Controls.Add(this.lblUsuario);
            this.pnlLogin.Controls.Add(this.txtUsuario);
            this.pnlLogin.Controls.Add(this.lblContrasena);
            this.pnlLogin.Controls.Add(this.txtContrasena);
            this.pnlLogin.Controls.Add(this.btnIngresar);
            this.pnlLogin.Controls.Add(this.lblError);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitle.Location = new Point(70, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "📦 Inventario";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = Color.Gray;
            this.lblSubtitle.Location = new Point(100, 75);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Sistema de Control de Inventario";

            // lblUsuario
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new Font("Segoe UI", 10F);
            this.lblUsuario.Location = new Point(50, 120);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "Usuario";

            // txtUsuario
            this.txtUsuario.Font = new Font("Segoe UI", 11F);
            this.txtUsuario.Location = new Point(50, 145);
            this.txtUsuario.Size = new Size(300, 32);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.BorderStyle = BorderStyle.FixedSingle;

            // lblContrasena
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = new Font("Segoe UI", 10F);
            this.lblContrasena.Location = new Point(50, 190);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Text = "Contraseña";

            // txtContrasena
            this.txtContrasena.Font = new Font("Segoe UI", 11F);
            this.txtContrasena.Location = new Point(50, 215);
            this.txtContrasena.Size = new Size(300, 32);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.PasswordChar = '●';
            this.txtContrasena.BorderStyle = BorderStyle.FixedSingle;

            // btnIngresar
            this.btnIngresar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnIngresar.FlatStyle = FlatStyle.Flat;
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnIngresar.ForeColor = Color.White;
            this.btnIngresar.Location = new Point(50, 280);
            this.btnIngresar.Size = new Size(300, 45);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Text = "Iniciar Sesión";
            this.btnIngresar.Cursor = Cursors.Hand;
            this.btnIngresar.Click += new EventHandler(this.btnIngresar_Click);

            // lblError
            this.lblError.AutoSize = true;
            this.lblError.Font = new Font("Segoe UI", 9F);
            this.lblError.ForeColor = Color.Red;
            this.lblError.Location = new Point(50, 335);
            this.lblError.Name = "lblError";
            this.lblError.Text = "";
            this.lblError.Visible = false;

            // FrmLogin
            this.AcceptButton = this.btnIngresar;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 500);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Sistema de Inventario - Login";
            this.pnlMain.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.ResumeLayout(false);
        }

        private Panel pnlMain;
        private Panel pnlLogin;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Button btnIngresar;
        private Label lblError;
    }
}
