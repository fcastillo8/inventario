using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class ArticuloRepository
    {
        public IEnumerable<Articulo> ObtenerTodos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Articulo>(@"
                SELECT a.*, 
                       t.Nombre as TipoInventarioNombre,
                       ISNULL((SELECT SUM(CantidadDisponible) FROM Existencias e WHERE e.ArticuloId = a.Id), 0) as ExistenciaTotal
                FROM Articulos a 
                INNER JOIN TiposInventario t ON a.TipoInventarioId = t.Id 
                ORDER BY a.Nombre");
        }

        public IEnumerable<Articulo> ObtenerActivos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Articulo>(@"
                SELECT a.*, 
                       t.Nombre as TipoInventarioNombre,
                       ISNULL((SELECT SUM(CantidadDisponible) FROM Existencias e WHERE e.ArticuloId = a.Id), 0) as ExistenciaTotal
                FROM Articulos a 
                INNER JOIN TiposInventario t ON a.TipoInventarioId = t.Id 
                WHERE a.Activo = 1 
                ORDER BY a.Nombre");
        }

        public Articulo? ObtenerPorId(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<Articulo>(@"
                SELECT a.*, 
                       t.Nombre as TipoInventarioNombre,
                       ISNULL((SELECT SUM(CantidadDisponible) FROM Existencias e WHERE e.ArticuloId = a.Id), 0) as ExistenciaTotal
                FROM Articulos a 
                INNER JOIN TiposInventario t ON a.TipoInventarioId = t.Id 
                WHERE a.Id = @Id", new { Id = id });
        }

        public IEnumerable<Articulo> Buscar(string? termino, int? tipoInventarioId)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = @"
                SELECT a.*, 
                       t.Nombre as TipoInventarioNombre,
                       ISNULL((SELECT SUM(CantidadDisponible) FROM Existencias e WHERE e.ArticuloId = a.Id), 0) as ExistenciaTotal
                FROM Articulos a 
                INNER JOIN TiposInventario t ON a.TipoInventarioId = t.Id 
                WHERE a.Activo = 1";
            
            if (!string.IsNullOrEmpty(termino))
                sql += " AND (a.Codigo LIKE @Termino OR a.Nombre LIKE @Termino)";
            if (tipoInventarioId.HasValue)
                sql += " AND a.TipoInventarioId = @TipoInventarioId";
            
            sql += " ORDER BY a.Nombre";
            
            return connection.Query<Articulo>(sql, new { 
                Termino = $"%{termino}%", 
                TipoInventarioId = tipoInventarioId 
            });
        }

        public bool ExisteCodigo(string codigo, int? exceptoId = null)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = exceptoId.HasValue
                ? "SELECT COUNT(*) FROM Articulos WHERE Codigo = @Codigo AND Id != @Id"
                : "SELECT COUNT(*) FROM Articulos WHERE Codigo = @Codigo";
            return connection.ExecuteScalar<int>(sql, new { Codigo = codigo, Id = exceptoId }) > 0;
        }

        public int Insertar(Articulo articulo)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Articulos (Codigo, Nombre, Descripcion, TipoInventarioId, PrecioUnitario, CostoUnitario, PuntoReorden, Activo, FechaCreacion)
                VALUES (@Codigo, @Nombre, @Descripcion, @TipoInventarioId, @PrecioUnitario, @CostoUnitario, @PuntoReorden, @Activo, @FechaCreacion);
                SELECT SCOPE_IDENTITY();", articulo);
        }

        public bool Actualizar(Articulo articulo)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute(@"
                UPDATE Articulos SET 
                    Codigo = @Codigo,
                    Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    TipoInventarioId = @TipoInventarioId,
                    PrecioUnitario = @PrecioUnitario,
                    CostoUnitario = @CostoUnitario,
                    PuntoReorden = @PuntoReorden,
                    Activo = @Activo
                WHERE Id = @Id", articulo) > 0;
        }

        public bool Eliminar(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute("UPDATE Articulos SET Activo = 0 WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
