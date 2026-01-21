using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class AlmacenRepository
    {
        public IEnumerable<Almacen> ObtenerTodos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Almacen>("SELECT * FROM Almacenes ORDER BY Nombre");
        }

        public IEnumerable<Almacen> ObtenerActivos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Almacen>("SELECT * FROM Almacenes WHERE Activo = 1 ORDER BY Nombre");
        }

        public Almacen? ObtenerPorId(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<Almacen>("SELECT * FROM Almacenes WHERE Id = @Id", new { Id = id });
        }

        public bool ExisteCodigo(string codigo, int? exceptoId = null)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = exceptoId.HasValue
                ? "SELECT COUNT(*) FROM Almacenes WHERE Codigo = @Codigo AND Id != @Id"
                : "SELECT COUNT(*) FROM Almacenes WHERE Codigo = @Codigo";
            return connection.ExecuteScalar<int>(sql, new { Codigo = codigo, Id = exceptoId }) > 0;
        }

        public int Insertar(Almacen almacen)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Almacenes (Codigo, Nombre, Ubicacion, Telefono, Activo)
                VALUES (@Codigo, @Nombre, @Ubicacion, @Telefono, @Activo);
                SELECT SCOPE_IDENTITY();", almacen);
        }

        public bool Actualizar(Almacen almacen)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute(@"
                UPDATE Almacenes SET 
                    Codigo = @Codigo,
                    Nombre = @Nombre,
                    Ubicacion = @Ubicacion,
                    Telefono = @Telefono,
                    Activo = @Activo
                WHERE Id = @Id", almacen) > 0;
        }

        public bool Eliminar(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute("UPDATE Almacenes SET Activo = 0 WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
