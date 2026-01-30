using Microsoft.Data.SqlClient;
using Dapper;
using SistemaInventario.Data;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace SistemaInventario.Tests
{
    public static class TestHelper
    {
        private const string ConnectionString = "Server=localhost;Database=SistemaInventarioTests;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False;";
        private const string MasterConnectionString = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Pooling=False;";

        public static void InitializeDatabase()
        {
            // 1. Point Context to Test DB
            DatabaseContext.ConnectionString = ConnectionString;

            // 2. Drop and Recreate DB to ensure clean state
            using (var connection = new SqlConnection(MasterConnectionString))
            {
                connection.Open();
                var sql = @"
                    IF EXISTS (SELECT name FROM sys.databases WHERE name = 'SistemaInventarioTests')
                    BEGIN
                        ALTER DATABASE SistemaInventarioTests SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                        DROP DATABASE SistemaInventarioTests;
                    END
                    CREATE DATABASE SistemaInventarioTests;";
                connection.Execute(sql);
            }

            // 3. Initialize Schema using the Application's own logic
            // This ensures we verify that InitializeDatabase works correctly too
            DatabaseContext.InitializeDatabase();

            // 4. Seed basic data if necessary (e.g. Types, Warehouses)
            SeedBasicData();
        }

        private static void SeedBasicData()
        {
            using var connection = DatabaseContext.GetConnection();
            
            // Warehouse
            connection.Execute("INSERT INTO Almacenes (Codigo, Nombre, Activo) VALUES ('MAIN', 'Almacen Principal', 1)");
            
            // Inventory Type
            connection.Execute("INSERT INTO TiposInventario (Codigo, Nombre, Descripcion, Activo, CuentaContable) VALUES ('TEST', 'Tipo Test', 'Descripcion Test', 1, '1105-01')");
        }
    }
}
