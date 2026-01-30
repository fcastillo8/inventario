namespace SistemaInventario.Models
{
    public class TipoInventario
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string CuentaContable { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
