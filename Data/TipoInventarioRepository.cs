using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class TipoInventarioRepository
    {
        public IEnumerable<TipoInventario> ObtenerTodos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<TipoInventario>("SELECT * FROM TiposInventario ORDER BY Nombre");
        }

        public IEnumerable<TipoInventario> ObtenerActivos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<TipoInventario>("SELECT * FROM TiposInventario WHERE Activo = 1 ORDER BY Nombre");
        }

        public TipoInventario? ObtenerPorId(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<TipoInventario>("SELECT * FROM TiposInventario WHERE Id = @Id", new { Id = id });
        }

        public bool ExisteCodigo(string codigo, int? exceptoId = null)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = exceptoId.HasValue
                ? "SELECT COUNT(*) FROM TiposInventario WHERE Codigo = @Codigo AND Id != @Id"
                : "SELECT COUNT(*) FROM TiposInventario WHERE Codigo = @Codigo";
            return connection.ExecuteScalar<int>(sql, new { Codigo = codigo, Id = exceptoId }) > 0;
        }

        public int Insertar(TipoInventario tipo)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO TiposInventario (Codigo, Nombre, Descripcion, CuentaContable, Activo)
                VALUES (@Codigo, @Nombre, @Descripcion, @CuentaContable, @Activo);
                SELECT SCOPE_IDENTITY();", tipo);
        }

        public bool Actualizar(TipoInventario tipo)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute(@"
                UPDATE TiposInventario SET 
                    Codigo = @Codigo,
                    Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    CuentaContable = @CuentaContable,
                    Activo = @Activo
                WHERE Id = @Id", tipo) > 0;
        }

        public bool Eliminar(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute("UPDATE TiposInventario SET Activo = 0 WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
