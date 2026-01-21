using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class ExistenciaRepository
    {
        public IEnumerable<Existencia> ObtenerTodas()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Existencia>(@"
                SELECT e.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, a.PuntoReorden
                FROM Existencias e
                INNER JOIN Articulos a ON e.ArticuloId = a.Id
                INNER JOIN Almacenes al ON e.AlmacenId = al.Id
                ORDER BY al.Nombre, a.Nombre");
        }

        public IEnumerable<Existencia> BuscarPorCriterios(int? almacenId, int? articuloId, DateTime? fechaDesde, DateTime? fechaHasta)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = @"
                SELECT e.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, a.PuntoReorden
                FROM Existencias e
                INNER JOIN Articulos a ON e.ArticuloId = a.Id
                INNER JOIN Almacenes al ON e.AlmacenId = al.Id
                WHERE 1=1";

            if (almacenId.HasValue)
                sql += " AND e.AlmacenId = @AlmacenId";
            if (articuloId.HasValue)
                sql += " AND e.ArticuloId = @ArticuloId";
            if (fechaDesde.HasValue)
                sql += " AND e.FechaActualizacion >= @FechaDesde";
            if (fechaHasta.HasValue)
                sql += " AND e.FechaActualizacion <= @FechaHasta";

            sql += " ORDER BY al.Nombre, a.Nombre";

            return connection.Query<Existencia>(sql, new { 
                AlmacenId = almacenId, 
                ArticuloId = articuloId,
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta
            });
        }

        public IEnumerable<Existencia> ObtenerBajoPuntoReorden()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Existencia>(@"
                SELECT e.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, a.PuntoReorden
                FROM Existencias e
                INNER JOIN Articulos a ON e.ArticuloId = a.Id
                INNER JOIN Almacenes al ON e.AlmacenId = al.Id
                WHERE e.CantidadDisponible < a.PuntoReorden AND a.Activo = 1
                ORDER BY al.Nombre, a.Nombre");
        }

        public Existencia? ObtenerPorArticuloAlmacen(int articuloId, int almacenId)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<Existencia>(@"
                SELECT e.*, a.Codigo as ArticuloCodigo, a.Nombre as ArticuloNombre, 
                       al.Nombre as AlmacenNombre, a.PuntoReorden
                FROM Existencias e
                INNER JOIN Articulos a ON e.ArticuloId = a.Id
                INNER JOIN Almacenes al ON e.AlmacenId = al.Id
                WHERE e.ArticuloId = @ArticuloId AND e.AlmacenId = @AlmacenId",
                new { ArticuloId = articuloId, AlmacenId = almacenId });
        }

        public int Insertar(Existencia existencia)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Existencias (ArticuloId, AlmacenId, CantidadDisponible, FechaActualizacion)
                VALUES (@ArticuloId, @AlmacenId, @CantidadDisponible, @FechaActualizacion);
                SELECT SCOPE_IDENTITY();", existencia);
        }

        public bool Actualizar(Existencia existencia)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute(@"
                UPDATE Existencias SET 
                    CantidadDisponible = @CantidadDisponible,
                    FechaActualizacion = @FechaActualizacion
                WHERE Id = @Id", existencia) > 0;
        }

        public bool ActualizarCantidad(int articuloId, int almacenId, int cantidad, bool esIncremento)
        {
            using var connection = DatabaseContext.GetConnection();
            
            // Verificar si existe
            var existencia = ObtenerPorArticuloAlmacen(articuloId, almacenId);
            
            if (existencia == null)
            {
                // Crear nueva existencia
                Insertar(new Existencia
                {
                    ArticuloId = articuloId,
                    AlmacenId = almacenId,
                    CantidadDisponible = esIncremento ? cantidad : -cantidad,
                    FechaActualizacion = DateTime.Now
                });
                return true;
            }
            else
            {
                // Actualizar existente
                var nuevaCantidad = esIncremento 
                    ? existencia.CantidadDisponible + cantidad 
                    : existencia.CantidadDisponible - cantidad;
                
                return connection.Execute(@"
                    UPDATE Existencias SET 
                        CantidadDisponible = @Cantidad,
                        FechaActualizacion = GETDATE()
                    WHERE ArticuloId = @ArticuloId AND AlmacenId = @AlmacenId",
                    new { Cantidad = nuevaCantidad, ArticuloId = articuloId, AlmacenId = almacenId }) > 0;
            }
        }
    }
}
