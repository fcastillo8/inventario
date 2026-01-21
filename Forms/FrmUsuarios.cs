using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioRepository _repository = new();
        private Usuario? _usuarioSeleccionado;

        public FrmUsuarios()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.dgvDatos = new DataGridView();
            this.pnlFormulario = new Panel();
            this.lblTitulo = new Label();
            this.lblNombreUsuario = new Label();
            this.txtNombreUsuario = new TextBox();
            this.lblContrasena = new Label();
            this.txtContrasena = new TextBox();
            this.lblRol = new Label();
            this.cboRol = new ComboBox();
            this.chkActivo = new CheckBox();
            this.btnNuevo = new Button();
            this.btnGuardar = new Button();
            this.btnEliminar = new Button();
            this.btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.pnlFormulario.SuspendLayout();
            this.SuspendLayout();

            // dgvDatos
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            this.dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.BackgroundColor = Color.White;
            this.dgvDatos.BorderStyle = BorderStyle.None;
            this.dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new Point(12, 12);
            this.dgvDatos.MultiSelect = false;
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new Size(500, 400);
            this.dgvDatos.CellClick += DgvDatos_CellClick;

            // pnlFormulario
            this.pnlFormulario.BackColor = Color.White;
            this.pnlFormulario.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFormulario.Controls.Add(this.lblTitulo);
            this.pnlFormulario.Controls.Add(this.lblNombreUsuario);
            this.pnlFormulario.Controls.Add(this.txtNombreUsuario);
            this.pnlFormulario.Controls.Add(this.lblContrasena);
            this.pnlFormulario.Controls.Add(this.txtContrasena);
            this.pnlFormulario.Controls.Add(this.lblRol);
            this.pnlFormulario.Controls.Add(this.cboRol);
            this.pnlFormulario.Controls.Add(this.chkActivo);
            this.pnlFormulario.Controls.Add(this.btnNuevo);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnEliminar);
            this.pnlFormulario.Controls.Add(this.btnCancelar);
            this.pnlFormulario.Location = new Point(530, 12);
            this.pnlFormulario.Size = new Size(300, 400);

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(260, 30);
            this.lblTitulo.Text = "👤 Gestión de Usuarios";

            // lblNombreUsuario
            this.lblNombreUsuario.Location = new Point(20, 60);
            this.lblNombreUsuario.Size = new Size(100, 20);
            this.lblNombreUsuario.Text = "Nombre Usuario:";

            // txtNombreUsuario
            this.txtNombreUsuario.Location = new Point(20, 80);
            this.txtNombreUsuario.Size = new Size(260, 25);

            // lblContrasena
            this.lblContrasena.Location = new Point(20, 115);
            this.lblContrasena.Size = new Size(100, 20);
            this.lblContrasena.Text = "Contraseña:";

            // txtContrasena
            this.txtContrasena.Location = new Point(20, 135);
            this.txtContrasena.Size = new Size(260, 25);
            this.txtContrasena.PasswordChar = '●';

            // lblRol
            this.lblRol.Location = new Point(20, 170);
            this.lblRol.Size = new Size(100, 20);
            this.lblRol.Text = "Rol:";

            // cboRol
            this.cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRol.Items.AddRange(new object[] { "Administrador", "Operador" });
            this.cboRol.Location = new Point(20, 190);
            this.cboRol.Size = new Size(260, 25);
            this.cboRol.SelectedIndex = 1;

            // chkActivo
            this.chkActivo.Location = new Point(20, 230);
            this.chkActivo.Size = new Size(100, 25);
            this.chkActivo.Text = "Activo";
            this.chkActivo.Checked = true;

            // btnNuevo
            this.btnNuevo.BackColor = Color.FromArgb(34, 197, 94);
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.ForeColor = Color.White;
            this.btnNuevo.Location = new Point(20, 280);
            this.btnNuevo.Size = new Size(125, 35);
            this.btnNuevo.Text = "➕ Nuevo";
            this.btnNuevo.Click += BtnNuevo_Click;

            // btnGuardar
            this.btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.Location = new Point(155, 280);
            this.btnGuardar.Size = new Size(125, 35);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += BtnGuardar_Click;

            // btnEliminar
            this.btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.Location = new Point(20, 325);
            this.btnEliminar.Size = new Size(125, 35);
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.Click += BtnEliminar_Click;

            // btnCancelar
            this.btnCancelar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.Location = new Point(155, 325);
            this.btnCancelar.Size = new Size(125, 35);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += BtnCancelar_Click;

            // FrmUsuarios
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(850, 430);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.pnlFormulario);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmUsuarios";
            this.Text = "Gestión de Usuarios";
            this.StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.pnlFormulario.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CargarDatos()
        {
            var usuarios = _repository.ObtenerTodos().ToList();
            dgvDatos.DataSource = usuarios;
            
            if (dgvDatos.Columns.Contains("Contrasena"))
                dgvDatos.Columns["Contrasena"].Visible = false;
            if (dgvDatos.Columns.Contains("FechaCreacion"))
                dgvDatos.Columns["FechaCreacion"].Visible = false;
        }

        private void LimpiarFormulario()
        {
            _usuarioSeleccionado = null;
            txtNombreUsuario.Clear();
            txtContrasena.Clear();
            cboRol.SelectedIndex = 1;
            chkActivo.Checked = true;
            txtNombreUsuario.Focus();
        }

        private void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _usuarioSeleccionado = (Usuario)dgvDatos.Rows[e.RowIndex].DataBoundItem;
                txtNombreUsuario.Text = _usuarioSeleccionado.NombreUsuario;
                txtContrasena.Text = _usuarioSeleccionado.Contrasena;
                cboRol.SelectedItem = _usuarioSeleccionado.Rol;
                chkActivo.Checked = _usuarioSeleccionado.Activo;
            }
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Ingrese el nombre de usuario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Ingrese la contraseña", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_repository.ExisteNombreUsuario(txtNombreUsuario.Text.Trim(), _usuarioSeleccionado?.Id))
            {
                MessageBox.Show("El nombre de usuario ya existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var usuario = _usuarioSeleccionado ?? new Usuario();
                usuario.NombreUsuario = txtNombreUsuario.Text.Trim();
                usuario.Contrasena = txtContrasena.Text;
                usuario.Rol = cboRol.SelectedItem?.ToString() ?? "Operador";
                usuario.Activo = chkActivo.Checked;

                if (_usuarioSeleccionado == null)
                {
                    usuario.FechaCreacion = DateTime.Now;
                    _repository.Insertar(usuario);
                    MessageBox.Show("Usuario creado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _repository.Actualizar(usuario);
                    MessageBox.Show("Usuario actualizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarDatos();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un usuario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_usuarioSeleccionado.NombreUsuario == "admin")
            {
                MessageBox.Show("No se puede eliminar el usuario administrador", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmar", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Eliminar(_usuarioSeleccionado.Id);
                CargarDatos();
                LimpiarFormulario();
                MessageBox.Show("Usuario eliminado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private DataGridView dgvDatos;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblNombreUsuario;
        private TextBox txtNombreUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Label lblRol;
        private ComboBox cboRol;
        private CheckBox chkActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCancelar;
    }
}
