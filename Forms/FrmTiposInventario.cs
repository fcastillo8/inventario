using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmTiposInventario : Form
    {
        private readonly TipoInventarioRepository _repository = new();
        private TipoInventario? _seleccionado;

        public FrmTiposInventario()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.dgvDatos = new DataGridView();
            this.pnlFormulario = new Panel();
            this.lblTitulo = new Label();
            this.lblCodigo = new Label();
            this.txtCodigo = new TextBox();
            this.lblNombre = new Label();
            this.txtNombre = new TextBox();
            this.lblCuenta = new Label();
            this.txtCuenta = new TextBox();
            this.lblDescripcion = new Label();
            this.txtDescripcion = new TextBox();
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
            this.dgvDatos.Location = new Point(12, 12);
            this.dgvDatos.MultiSelect = false;
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new Size(500, 450);
            this.dgvDatos.CellClick += DgvDatos_CellClick;

            // pnlFormulario
            this.pnlFormulario.BackColor = Color.White;
            this.pnlFormulario.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFormulario.Controls.Add(this.lblTitulo);
            this.pnlFormulario.Controls.Add(this.lblCodigo);
            this.pnlFormulario.Controls.Add(this.txtCodigo);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.txtNombre);
            this.pnlFormulario.Controls.Add(this.lblCuenta);
            this.pnlFormulario.Controls.Add(this.txtCuenta);
            this.pnlFormulario.Controls.Add(this.lblDescripcion);
            this.pnlFormulario.Controls.Add(this.txtDescripcion);
            this.pnlFormulario.Controls.Add(this.chkActivo);
            this.pnlFormulario.Controls.Add(this.btnNuevo);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnEliminar);
            this.pnlFormulario.Controls.Add(this.btnCancelar);
            this.pnlFormulario.Location = new Point(530, 12);
            this.pnlFormulario.Location = new Point(530, 12);
            this.pnlFormulario.Size = new Size(300, 450);

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(260, 25);
            this.lblTitulo.Text = "📂 Tipos de Inventario";

            // lblCodigo
            this.lblCodigo.Location = new Point(20, 55);
            this.lblCodigo.Size = new Size(100, 20);
            this.lblCodigo.Text = "Código:";

            // txtCodigo
            this.txtCodigo.Location = new Point(20, 75);
            this.txtCodigo.Size = new Size(260, 25);

            // lblNombre
            this.lblNombre.Location = new Point(20, 110);
            this.lblNombre.Size = new Size(100, 20);
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Location = new Point(20, 130);
            this.txtNombre.Size = new Size(260, 25);

            // lblCuenta
            this.lblCuenta.Location = new Point(20, 165);
            this.lblCuenta.Size = new Size(100, 20);
            this.lblCuenta.Text = "Cuenta Contable:";

            // txtCuenta
            this.txtCuenta.Location = new Point(20, 185);
            this.txtCuenta.Size = new Size(260, 25);

            // lblDescripcion
            this.lblDescripcion.Location = new Point(20, 220);
            this.lblDescripcion.Size = new Size(100, 20);
            this.lblDescripcion.Text = "Descripción:";

            // txtDescripcion
            this.txtDescripcion.Location = new Point(20, 240);
            this.txtDescripcion.Size = new Size(260, 60);
            this.txtDescripcion.Multiline = true;

            // chkActivo
            this.chkActivo.Location = new Point(20, 310);
            this.chkActivo.Size = new Size(100, 25);
            this.chkActivo.Text = "Activo";
            this.chkActivo.Checked = true;

            // btnNuevo
            this.btnNuevo.BackColor = Color.FromArgb(34, 197, 94);
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.ForeColor = Color.White;
            this.btnNuevo.Location = new Point(20, 350);
            this.btnNuevo.Size = new Size(125, 35);
            this.btnNuevo.Text = "➕ Nuevo";
            this.btnNuevo.Click += BtnNuevo_Click;

            // btnGuardar
            this.btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.Location = new Point(155, 350);
            this.btnGuardar.Size = new Size(125, 35);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += BtnGuardar_Click;

            // btnEliminar
            this.btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.Location = new Point(20, 395);
            this.btnEliminar.Size = new Size(125, 35);
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.Click += BtnEliminar_Click;

            // btnCancelar
            this.btnCancelar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.Location = new Point(155, 395);
            this.btnCancelar.Size = new Size(125, 35);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += BtnCancelar_Click;

            // FrmTiposInventario
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(850, 480);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.pnlFormulario);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTiposInventario";
            this.Text = "Gestión de Tipos de Inventario";
            this.StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.pnlFormulario.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CargarDatos()
        {
            dgvDatos.DataSource = _repository.ObtenerTodos().ToList();
        }

        private void LimpiarFormulario()
        {
            _seleccionado = null;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCuenta.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            txtCodigo.Focus();
        }

        private void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _seleccionado = (TipoInventario)dgvDatos.Rows[e.RowIndex].DataBoundItem;
                txtCodigo.Text = _seleccionado.Codigo;
                txtNombre.Text = _seleccionado.Nombre;
                txtCuenta.Text = _seleccionado.CuentaContable;
                txtDescripcion.Text = _seleccionado.Descripcion;
                chkActivo.Checked = _seleccionado.Activo;
            }
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarFormulario();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Complete los campos obligatorios", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_repository.ExisteCodigo(txtCodigo.Text.Trim(), _seleccionado?.Id))
            {
                MessageBox.Show("El código ya existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var tipo = _seleccionado ?? new TipoInventario();
                tipo.Codigo = txtCodigo.Text.Trim();
                tipo.Nombre = txtNombre.Text.Trim();
                tipo.CuentaContable = txtCuenta.Text.Trim();
                tipo.Descripcion = txtDescripcion.Text.Trim();
                tipo.Activo = chkActivo.Checked;

                if (_seleccionado == null)
                    _repository.Insertar(tipo);
                else
                    _repository.Actualizar(tipo);

                MessageBox.Show("Guardado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (_seleccionado == null)
            {
                MessageBox.Show("Seleccione un registro", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar?", "Confirmar", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Eliminar(_seleccionado.Id);
                CargarDatos();
                LimpiarFormulario();
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e) => LimpiarFormulario();

        private DataGridView dgvDatos;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCuenta;
        private TextBox txtCuenta;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private CheckBox chkActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCancelar;
    }
}
