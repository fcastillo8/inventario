using SistemaInventario.Data;
using SistemaInventario.Models;
using System;
using System.Linq;

namespace SistemaInventario
{
    class TestConnection
    {
        public static void Run()
        {
            Console.WriteLine("--- CREANDO USUARIO DE PRUEBA ---");
            
            try
            {
                DatabaseContext.InitializeDatabase();
                var userRepo = new UsuarioRepository();
                
                string nombreUsuario = "f@p";
                string contrasena = "123";
                
                if (userRepo.ExisteNombreUsuario(nombreUsuario))
                {
                    Console.WriteLine($"⚠️ El usuario '{nombreUsuario}' ya existe.");
                }
                else
                {
                    userRepo.Insertar(new Usuario 
                    { 
                        NombreUsuario = nombreUsuario, 
                        Contrasena = contrasena, 
                        Rol = "Administrador",
                        Activo = true,
                        FechaCreacion = DateTime.Now
                    });
                    Console.WriteLine($"✅ Usuario '{nombreUsuario}' creado exitosamente con contraseña '{contrasena}'.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n❌ ERROR:");
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
