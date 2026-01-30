using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmArticulos : Form
    {
        private readonly ArticuloRepository _repository = new();
        private readonly TipoInventarioRepository _tipoRepository = new();
        private Articulo? _seleccionado;

        public FrmArticulos()
        {
            InitializeComponent();
            CargarTipos();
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
            this.lblDescripcion = new Label();
            this.txtDescripcion = new TextBox();
            this.lblTipo = new Label();
            this.cboTipo = new ComboBox();
            this.lblCosto = new Label();
            this.numCosto = new NumericUpDown();
            this.lblPrecio = new Label();
            this.numPrecio = new NumericUpDown();
            this.lblPuntoReorden = new Label();
            this.numPuntoReorden = new NumericUpDown();
            this.chkActivo = new CheckBox();
            this.btnNuevo = new Button();
            this.btnGuardar = new Button();
            this.btnEliminar = new Button();
            this.btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPuntoReorden)).BeginInit();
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
            this.dgvDatos.Size = new Size(550, 500);
            this.dgvDatos.CellClick += DgvDatos_CellClick;

            // pnlFormulario
            this.pnlFormulario.BackColor = Color.White;
            this.pnlFormulario.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFormulario.Controls.Add(this.lblTitulo);
            this.pnlFormulario.Controls.Add(this.lblCodigo);
            this.pnlFormulario.Controls.Add(this.txtCodigo);
            this.pnlFormulario.Controls.Add(this.lblNombre);
            this.pnlFormulario.Controls.Add(this.txtNombre);
            this.pnlFormulario.Controls.Add(this.lblDescripcion);
            this.pnlFormulario.Controls.Add(this.txtDescripcion);
            this.pnlFormulario.Controls.Add(this.lblTipo);
            this.pnlFormulario.Controls.Add(this.cboTipo);
            this.pnlFormulario.Controls.Add(this.lblCosto);
            this.pnlFormulario.Controls.Add(this.numCosto);
            this.pnlFormulario.Controls.Add(this.lblPrecio);
            this.pnlFormulario.Controls.Add(this.numPrecio);
            this.pnlFormulario.Controls.Add(this.lblPuntoReorden);
            this.pnlFormulario.Controls.Add(this.numPuntoReorden);
            this.pnlFormulario.Controls.Add(this.chkActivo);
            this.pnlFormulario.Controls.Add(this.btnNuevo);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnEliminar);
            this.pnlFormulario.Controls.Add(this.btnCancelar);
            this.pnlFormulario.Location = new Point(580, 12);
            this.pnlFormulario.Size = new Size(320, 500);

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(280, 25);
            this.lblTitulo.Text = "📦 Gestión de Artículos";

            // lblCodigo
            this.lblCodigo.Location = new Point(20, 50);
            this.lblCodigo.Size = new Size(100, 18);
            this.lblCodigo.Text = "Código:";

            // txtCodigo
            this.txtCodigo.Location = new Point(20, 68);
            this.txtCodigo.Size = new Size(280, 25);

            // lblNombre
            this.lblNombre.Location = new Point(20, 96);
            this.lblNombre.Size = new Size(100, 18);
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Location = new Point(20, 114);
            this.txtNombre.Size = new Size(280, 25);

            // lblDescripcion
            this.lblDescripcion.Location = new Point(20, 142);
            this.lblDescripcion.Size = new Size(100, 18);
            this.lblDescripcion.Text = "Descripción:";

            // txtDescripcion
            this.txtDescripcion.Location = new Point(20, 160);
            this.txtDescripcion.Size = new Size(280, 45);
            this.txtDescripcion.Multiline = true;

            // lblTipo
            this.lblTipo.Location = new Point(20, 210);
            this.lblTipo.Size = new Size(100, 18);
            this.lblTipo.Text = "Tipo Inventario:";

            // cboTipo
            this.cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTipo.Location = new Point(20, 228);
            this.cboTipo.Size = new Size(280, 25);

            // lblCosto
            this.lblCosto.Location = new Point(20, 260);
            this.lblCosto.Size = new Size(100, 18);
            this.lblCosto.Text = "Costo Unitario:";

            // numCosto
            this.numCosto.DecimalPlaces = 2;
            this.numCosto.Maximum = 999999;
            this.numCosto.Location = new Point(20, 278);
            this.numCosto.Size = new Size(130, 25);

            // lblPrecio
            this.lblPrecio.Location = new Point(160, 260);
            this.lblPrecio.Size = new Size(100, 18);
            this.lblPrecio.Text = "Precio Unitario:";

            // numPrecio
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Maximum = 999999;
            this.numPrecio.Location = new Point(160, 278);
            this.numPrecio.Size = new Size(130, 25);

            // lblPuntoReorden
            this.lblPuntoReorden.Location = new Point(20, 310);
            this.lblPuntoReorden.Size = new Size(100, 18);
            this.lblPuntoReorden.Text = "Pto. Reorden:";

            // numPuntoReorden
            this.numPuntoReorden.Maximum = 99999;
            this.numPuntoReorden.Location = new Point(20, 328);
            this.numPuntoReorden.Size = new Size(140, 25);

            // chkActivo
            this.chkActivo.Location = new Point(20, 365);
            this.chkActivo.Size = new Size(100, 25);
            this.chkActivo.Text = "Activo";
            this.chkActivo.Checked = true;

            // btnNuevo
            this.btnNuevo.BackColor = Color.FromArgb(34, 197, 94);
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.ForeColor = Color.White;
            this.btnNuevo.Location = new Point(20, 405);
            this.btnNuevo.Size = new Size(135, 35);
            this.btnNuevo.Text = "➕ Nuevo";
            this.btnNuevo.Click += BtnNuevo_Click;

            // btnGuardar
            this.btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.Location = new Point(165, 405);
            this.btnGuardar.Size = new Size(135, 35);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += BtnGuardar_Click;

            // btnEliminar
            this.btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            this.btnEliminar.FlatStyle = FlatStyle.Flat;
            this.btnEliminar.ForeColor = Color.White;
            this.btnEliminar.Location = new Point(20, 450);
            this.btnEliminar.Size = new Size(135, 35);
            this.btnEliminar.Text = "🗑️ Eliminar";
            this.btnEliminar.Click += BtnEliminar_Click;

            // btnCancelar
            this.btnCancelar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.Location = new Point(165, 450);
            this.btnCancelar.Size = new Size(135, 35);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += BtnCancelar_Click;

            // FrmArticulos
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(920, 530);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.pnlFormulario);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmArticulos";
            this.Text = "Gestión de Artículos";
            this.StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPuntoReorden)).EndInit();
            this.pnlFormulario.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CargarTipos()
        {
            var tipos = _tipoRepository.ObtenerActivos().ToList();
            cboTipo.DataSource = tipos;
            cboTipo.DisplayMember = "Nombre";
            cboTipo.ValueMember = "Id";
        }

        private void CargarDatos()
        {
            var articulos = _repository.ObtenerTodos().ToList();
            dgvDatos.DataSource = articulos;
            
            // Ocultar columnas innecesarias
            if (dgvDatos.Columns.Contains("TipoInventarioId"))
                dgvDatos.Columns["TipoInventarioId"].Visible = false;
            if (dgvDatos.Columns.Contains("FechaCreacion"))
                dgvDatos.Columns["FechaCreacion"].Visible = false;
        }

        private void LimpiarFormulario()
        {
            _seleccionado = null;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            if (cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;
            numPrecio.Value = 0;
            numCosto.Value = 0;
            numPuntoReorden.Value = 0;
            chkActivo.Checked = true;
            txtCodigo.Focus();
        }

        private void DgvDatos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _seleccionado = (Articulo)dgvDatos.Rows[e.RowIndex].DataBoundItem;
                txtCodigo.Text = _seleccionado.Codigo;
                txtNombre.Text = _seleccionado.Nombre;
                txtDescripcion.Text = _seleccionado.Descripcion;
                cboTipo.SelectedValue = _seleccionado.TipoInventarioId;
                numPrecio.Value = _seleccionado.PrecioUnitario;
                numCosto.Value = _seleccionado.CostoUnitario;
                numPuntoReorden.Value = _seleccionado.PuntoReorden;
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

            if (cboTipo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un tipo de inventario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_repository.ExisteCodigo(txtCodigo.Text.Trim(), _seleccionado?.Id))
            {
                MessageBox.Show("El código ya existe", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var articulo = _seleccionado ?? new Articulo();
                articulo.Codigo = txtCodigo.Text.Trim();
                articulo.Nombre = txtNombre.Text.Trim();
                articulo.Descripcion = txtDescripcion.Text.Trim();
                articulo.TipoInventarioId = (int)cboTipo.SelectedValue!;
                articulo.PrecioUnitario = numPrecio.Value;
                articulo.CostoUnitario = numCosto.Value;
                articulo.PuntoReorden = (int)numPuntoReorden.Value;
                articulo.Activo = chkActivo.Checked;

                if (_seleccionado == null)
                {
                    articulo.FechaCreacion = DateTime.Now;
                    _repository.Insertar(articulo);
                }
                else
                {
                    _repository.Actualizar(articulo);
                }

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
                MessageBox.Show("Seleccione un artículo", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este artículo?", "Confirmar", 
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
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblPrecio;
        private NumericUpDown numPrecio;
        private Label lblCosto;
        private NumericUpDown numCosto;
        private Label lblPuntoReorden;
        private NumericUpDown numPuntoReorden;
        private CheckBox chkActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCancelar;
    }
}
