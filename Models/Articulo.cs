namespace SistemaInventario.Models
{
    public class Articulo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int TipoInventarioId { get; set; }
        public string TipoInventarioNombre { get; set; } = string.Empty; // Para joins
        public decimal PrecioUnitario { get; set; }
        public decimal CostoUnitario { get; set; }
        public int PuntoReorden { get; set; }
        public bool Activo { get; set; } = true;
        public int ExistenciaTotal { get; set; } // Propiedad calculada/leída para visualización
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
