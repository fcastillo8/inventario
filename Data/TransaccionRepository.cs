using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class TransaccionRepository
    {
        private readonly ExistenciaRepository _existenciaRepository = new();

        public IEnumerable<Transaccion> ObtenerTodas()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Transaccion>(@"
                SELECT t.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, u.NombreUsuario as UsuarioNombre,
                       (t.Cantidad * t.CostoUnitario) as CostoTotal
                FROM Transacciones t
                INNER JOIN Articulos a ON t.ArticuloId = a.Id
                INNER JOIN Almacenes al ON t.AlmacenId = al.Id
                INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                ORDER BY t.Fecha DESC");
        }

        public IEnumerable<Transaccion> BuscarPorCriterios(int? almacenId, int? articuloId, string? tipoTransaccion, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = @"
                SELECT t.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, u.NombreUsuario as UsuarioNombre,
                       (t.Cantidad * t.CostoUnitario) as CostoTotal
                FROM Transacciones t
                INNER JOIN Articulos a ON t.ArticuloId = a.Id
                INNER JOIN Almacenes al ON t.AlmacenId = al.Id
                INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                WHERE 1=1";

            if (almacenId.HasValue)
                sql += " AND t.AlmacenId = @AlmacenId";
            if (articuloId.HasValue)
                sql += " AND t.ArticuloId = @ArticuloId";
            if (!string.IsNullOrEmpty(tipoTransaccion))
                sql += " AND t.TipoTransaccion = @TipoTransaccion";
            if (fechaDesde.HasValue)
                sql += " AND t.Fecha >= @FechaDesde";
            if (fechaHasta.HasValue)
                sql += " AND t.Fecha <= @FechaHasta";

            sql += " ORDER BY t.Fecha DESC";

            return connection.Query<Transaccion>(sql, new { 
                AlmacenId = almacenId, 
                ArticuloId = articuloId,
                TipoTransaccion = tipoTransaccion,
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta
            });
        }

        public int Insertar(Transaccion transaccion)
        {
            using var connection = DatabaseContext.GetConnection();
            
            // Insertar la transacción
            var id = connection.ExecuteScalar<int>(@"
                INSERT INTO Transacciones (ArticuloId, AlmacenId, TipoTransaccion, Cantidad, CostoUnitario, Fecha, Observaciones, UsuarioId)
                VALUES (@ArticuloId, @AlmacenId, @TipoTransaccion, @Cantidad, @CostoUnitario, @Fecha, @Observaciones, @UsuarioId);
                SELECT SCOPE_IDENTITY();", transaccion);

            // Actualizar existencias según el tipo de transacción
            bool esIncremento = transaccion.TipoTransaccion == "Entrada";
            if (transaccion.TipoTransaccion == "Ajuste")
            {
                // Para ajustes, la cantidad puede ser positiva o negativa
                esIncremento = transaccion.Cantidad > 0;
                transaccion.Cantidad = Math.Abs(transaccion.Cantidad);
            }
            
            _existenciaRepository.ActualizarCantidad(
                transaccion.ArticuloId, 
                transaccion.AlmacenId, 
                transaccion.Cantidad, 
                esIncremento);

            return id;
        }

        public IEnumerable<Transaccion> ObtenerPorArticulo(int articuloId)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Transaccion>(@"
                SELECT t.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, u.NombreUsuario as UsuarioNombre
                FROM Transacciones t
                INNER JOIN Articulos a ON t.ArticuloId = a.Id
                INNER JOIN Almacenes al ON t.AlmacenId = al.Id
                INNER JOIN Usuarios u ON t.UsuarioId = u.Id
                WHERE t.ArticuloId = @ArticuloId
                ORDER BY t.Fecha DESC",
                new { ArticuloId = articuloId });
        }
    }
}
