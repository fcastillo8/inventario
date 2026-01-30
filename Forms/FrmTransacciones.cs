using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.Forms
{
    public partial class FrmTransacciones : Form
    {
        private readonly TransaccionRepository _repository = new();
        private readonly AlmacenRepository _almacenRepository = new();
        private readonly ArticuloRepository _articuloRepository = new();

        public FrmTransacciones()
        {
            InitializeComponent();
            CargarCombos();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            this.dgvDatos = new DataGridView();
            this.pnlFormulario = new Panel();
            this.lblTitulo = new Label();
            this.lblArticulo = new Label();
            this.cboArticulo = new ComboBox();
            this.lblAlmacen = new Label();
            this.cboAlmacen = new ComboBox();
            this.lblTipo = new Label();
            this.cboTipo = new ComboBox();
            this.lblCantidad = new Label();
            this.numCantidad = new NumericUpDown();
            this.lblCosto = new Label();
            this.numCosto = new NumericUpDown();
            this.lblObservaciones = new Label();
            this.txtObservaciones = new TextBox();
            this.btnRegistrar = new Button();
            this.btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).BeginInit();
            this.pnlFormulario.SuspendLayout();
            this.SuspendLayout();

            // dgvDatos
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            this.dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.BackgroundColor = Color.White;
            this.dgvDatos.BorderStyle = BorderStyle.None;
            this.dgvDatos.Location = new Point(12, 12);
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new Size(580, 450);

            // pnlFormulario
            this.pnlFormulario.BackColor = Color.White;
            this.pnlFormulario.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFormulario.Controls.Add(this.lblTitulo);
            this.pnlFormulario.Controls.Add(this.lblArticulo);
            this.pnlFormulario.Controls.Add(this.cboArticulo);
            this.pnlFormulario.Controls.Add(this.lblAlmacen);
            this.pnlFormulario.Controls.Add(this.cboAlmacen);
            this.pnlFormulario.Controls.Add(this.lblTipo);
            this.pnlFormulario.Controls.Add(this.cboTipo);
            this.pnlFormulario.Controls.Add(this.lblCantidad);
            this.pnlFormulario.Controls.Add(this.numCantidad);
            this.pnlFormulario.Controls.Add(this.lblCosto);
            this.pnlFormulario.Controls.Add(this.numCosto);
            this.pnlFormulario.Controls.Add(this.lblObservaciones);
            this.pnlFormulario.Controls.Add(this.txtObservaciones);
            this.pnlFormulario.Controls.Add(this.btnRegistrar);
            this.pnlFormulario.Controls.Add(this.btnLimpiar);
            this.pnlFormulario.Location = new Point(610, 12);
            this.pnlFormulario.Size = new Size(320, 500);

            // lblTitulo
            this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Size = new Size(280, 25);
            this.lblTitulo.Text = "📝 Nueva Transacción";

            // lblArticulo
            this.lblArticulo.Location = new Point(20, 55);
            this.lblArticulo.Size = new Size(100, 20);
            this.lblArticulo.Text = "Artículo:";

            // cboArticulo
            this.cboArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboArticulo.Location = new Point(20, 75);
            this.cboArticulo.Size = new Size(280, 25);

            // lblAlmacen
            this.lblAlmacen.Location = new Point(20, 110);
            this.lblAlmacen.Size = new Size(100, 20);
            this.lblAlmacen.Text = "Almacén:";

            // cboAlmacen
            this.cboAlmacen.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboAlmacen.Location = new Point(20, 130);
            this.cboAlmacen.Size = new Size(280, 25);

            // lblTipo
            this.lblTipo.Location = new Point(20, 165);
            this.lblTipo.Size = new Size(150, 20);
            this.lblTipo.Text = "Tipo de Transacción:";

            // cboTipo
            this.cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTipo.Items.AddRange(new object[] { "Entrada", "Salida", "Ajuste" });
            this.cboTipo.Location = new Point(20, 185);
            this.cboTipo.Size = new Size(280, 25);
            this.cboTipo.SelectedIndex = 0;

            // lblCantidad
            this.lblCantidad.Location = new Point(20, 220);
            this.lblCantidad.Size = new Size(100, 20);
            this.lblCantidad.Text = "Cantidad:";

            // numCantidad
            this.numCantidad.Location = new Point(20, 240);
            this.numCantidad.Maximum = 99999;
            this.numCantidad.Minimum = 1;
            this.numCantidad.Value = 1;
            this.numCantidad.Size = new Size(280, 25);

            // lblCosto
            this.lblCosto.Location = new Point(20, 275);
            this.lblCosto.Size = new Size(100, 20);
            this.lblCosto.Text = "Costo Unitario:";

            // numCosto
            this.numCosto.DecimalPlaces = 2;
            this.numCosto.Maximum = 999999;
            this.numCosto.Location = new Point(20, 295);
            this.numCosto.Size = new Size(280, 25);

            // lblObservaciones
            this.lblObservaciones.Location = new Point(20, 330);
            this.lblObservaciones.Size = new Size(100, 20);
            this.lblObservaciones.Text = "Observaciones:";

            // txtObservaciones
            this.txtObservaciones.Location = new Point(20, 350);
            this.txtObservaciones.Multiline = true;
            this.txtObservaciones.Size = new Size(280, 60);

            // btnRegistrar
            this.btnRegistrar.BackColor = Color.FromArgb(34, 197, 94);
            this.btnRegistrar.FlatStyle = FlatStyle.Flat;
            this.btnRegistrar.ForeColor = Color.White;
            this.btnRegistrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRegistrar.Location = new Point(20, 420);
            this.btnRegistrar.Size = new Size(135, 45);
            this.btnRegistrar.Text = "✅ Registrar";
            this.btnRegistrar.Click += BtnRegistrar_Click;

            // btnLimpiar
            this.btnLimpiar.BackColor = Color.FromArgb(107, 114, 128);
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.ForeColor = Color.White;
            this.btnLimpiar.Font = new Font("Segoe UI", 10F);
            this.btnLimpiar.Location = new Point(165, 420);
            this.btnLimpiar.Size = new Size(135, 45);
            this.btnLimpiar.Text = "🔄 Limpiar";
            this.btnLimpiar.Click += BtnLimpiar_Click;

            // FrmTransacciones
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.ClientSize = new Size(950, 530);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.pnlFormulario);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTransacciones";
            this.Text = "Gestión de Transacciones";
            this.StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).EndInit();
            this.pnlFormulario.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CargarCombos()
        {
            cboArticulo.DataSource = _articuloRepository.ObtenerActivos().ToList();
            cboArticulo.DisplayMember = "Nombre";
            cboArticulo.ValueMember = "Id";
            cboArticulo.SelectedIndexChanged += CboArticulo_SelectedIndexChanged;

            cboAlmacen.DataSource = _almacenRepository.ObtenerActivos().ToList();
            cboAlmacen.DisplayMember = "Nombre";
            cboAlmacen.ValueMember = "Id";
        }

        private void CargarDatos()
        {
            var transacciones = _repository.ObtenerTodas().ToList();
            dgvDatos.DataSource = transacciones;
            
            // Ocultar columnas ID
            if (dgvDatos.Columns.Contains("Id")) dgvDatos.Columns["Id"].Visible = false;
            if (dgvDatos.Columns.Contains("ArticuloId")) dgvDatos.Columns["ArticuloId"].Visible = false;
            if (dgvDatos.Columns.Contains("AlmacenId")) dgvDatos.Columns["AlmacenId"].Visible = false;
            if (dgvDatos.Columns.Contains("UsuarioId")) dgvDatos.Columns["UsuarioId"].Visible = false;

            // Colorear por tipo
            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                var trans = row.DataBoundItem as Transaccion;
                if (trans != null)
                {
                    switch (trans.TipoTransaccion)
                    {
                        case "Entrada":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
                            break;
                        case "Salida":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                            break;
                        case "Ajuste":
                            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                            break;
                    }
                }
            }
        }

        private void LimpiarFormulario()
        {
            if (cboArticulo.Items.Count > 0) cboArticulo.SelectedIndex = 0;
            if (cboAlmacen.Items.Count > 0) cboAlmacen.SelectedIndex = 0;
            cboTipo.SelectedIndex = 0;
            cboTipo.SelectedIndex = 0;
            numCantidad.Value = 1;
            numCosto.Value = 0;
            txtObservaciones.Clear();
        }

        private void CboArticulo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboArticulo.SelectedValue is int articuloId)
            {
                var articulo = _articuloRepository.ObtenerPorId(articuloId);
                if (articulo != null)
                {
                    numCosto.Value = articulo.CostoUnitario;
                }
            }
        }

        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            if (cboArticulo.SelectedValue == null || cboAlmacen.SelectedValue == null)
            {
                MessageBox.Show("Seleccione artículo y almacén", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var transaccion = new Transaccion
                {
                    ArticuloId = (int)cboArticulo.SelectedValue!,
                    AlmacenId = (int)cboAlmacen.SelectedValue!,
                    TipoTransaccion = cboTipo.SelectedItem?.ToString() ?? "Entrada",
                    Cantidad = (int)numCantidad.Value,
                    CostoUnitario = numCosto.Value,
                    Fecha = DateTime.Now,
                    Observaciones = txtObservaciones.Text.Trim(),
                    UsuarioId = FrmLogin.UsuarioActual?.Id ?? 1
                };

                _repository.Insertar(transaccion);
                MessageBox.Show("Transacción registrada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e) => LimpiarFormulario();

        private DataGridView dgvDatos;
        private Panel pnlFormulario;
        private Label lblTitulo;
        private Label lblArticulo;
        private ComboBox cboArticulo;
        private Label lblAlmacen;
        private ComboBox cboAlmacen;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblCantidad;
        private NumericUpDown numCantidad;
        private Label lblCosto;
        private NumericUpDown numCosto;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Button btnRegistrar;
        private Button btnLimpiar;
    }
}
