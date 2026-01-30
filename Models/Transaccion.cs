namespace SistemaInventario.Models
{
    public class Transaccion
    {
        public int Id { get; set; }
        public int ArticuloId { get; set; }
        public string ArticuloCodigo { get; set; } = string.Empty; // Para joins
        public string ArticuloNombre { get; set; } = string.Empty; // Para joins
        public int AlmacenId { get; set; }
        public string AlmacenNombre { get; set; } = string.Empty; // Para joins
        public string TipoTransaccion { get; set; } = string.Empty; // Entrada, Salida, Ajuste
        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal CostoTotal { get; set; } // Computed in DB or code
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Observaciones { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty; // Para joins
    }
}
