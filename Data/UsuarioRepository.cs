using Dapper;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class UsuarioRepository
    {
        public Usuario? ValidarCredenciales(string nombreUsuario, string contrasena)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<Usuario>(
                "SELECT * FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND Contrasena = @Contrasena AND Activo = 1",
                new { NombreUsuario = nombreUsuario, Contrasena = contrasena });
        }

        public IEnumerable<Usuario> ObtenerTodos()
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Query<Usuario>("SELECT * FROM Usuarios ORDER BY NombreUsuario");
        }

        public Usuario? ObtenerPorId(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.QueryFirstOrDefault<Usuario>("SELECT * FROM Usuarios WHERE Id = @Id", new { Id = id });
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int? exceptoId = null)
        {
            using var connection = DatabaseContext.GetConnection();
            var sql = exceptoId.HasValue
                ? "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND Id != @Id"
                : "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @NombreUsuario";
            return connection.ExecuteScalar<int>(sql, new { NombreUsuario = nombreUsuario, Id = exceptoId }) > 0;
        }

        public int Insertar(Usuario usuario)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol, Activo, FechaCreacion)
                VALUES (@NombreUsuario, @Contrasena, @Rol, @Activo, @FechaCreacion);
                SELECT SCOPE_IDENTITY();", usuario);
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute(@"
                UPDATE Usuarios SET 
                    NombreUsuario = @NombreUsuario,
                    Contrasena = @Contrasena,
                    Rol = @Rol,
                    Activo = @Activo
                WHERE Id = @Id", usuario) > 0;
        }

        public bool Eliminar(int id)
        {
            using var connection = DatabaseContext.GetConnection();
            return connection.Execute("UPDATE Usuarios SET Activo = 0 WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
