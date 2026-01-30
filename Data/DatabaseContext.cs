using Microsoft.Data.SqlClient;
using System.Data;

namespace SistemaInventario.Data
{
    public static class DatabaseContext
    {
        // Cadena de conexión - Modificar según tu configuración
        private static string _connectionString = 
            "Server=localhost;Database=SistemaInventario;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        public static IDbConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static void InitializeDatabase()
        {
            // Primero, verificar si la base de datos existe, si no crearla
            var masterConnection = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
            
            using (var connection = new SqlConnection(masterConnection))
            {
                connection.Open();
                var checkDbSql = @"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SistemaInventario')
                    BEGIN
                        CREATE DATABASE SistemaInventario
                    END";
                
                using (var command = new SqlCommand(checkDbSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            // Luego crear las tablas
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                var createTablesSql = @"
                    -- Tabla Usuarios
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
                    BEGIN
                        CREATE TABLE Usuarios (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
                            Contrasena NVARCHAR(256) NOT NULL,
                            Rol NVARCHAR(20) NOT NULL DEFAULT 'Operador',
                            Activo BIT NOT NULL DEFAULT 1,
                            FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
                        )
                    END

                    -- Tabla TiposInventario
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TiposInventario' AND xtype='U')
                    BEGIN
                        CREATE TABLE TiposInventario (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Codigo NVARCHAR(20) NOT NULL UNIQUE,
                            Nombre NVARCHAR(100) NOT NULL,
                            Descripcion NVARCHAR(500),
                            CuentaContable NVARCHAR(50),
                            Activo BIT NOT NULL DEFAULT 1
                        )
                    END

                    -- Actualización Tabla TiposInventario (Si ya existe pero no tiene CuentaContable)
                    IF EXISTS(SELECT * FROM sys.columns WHERE Name = N'CuentaContable' AND Object_ID = Object_ID(N'TiposInventario'))
                    BEGIN
                        -- Columna existe
                        PRINT 'Columna CuentaContable ya existe en TiposInventario'
                    END
                    ELSE
                    BEGIN
                        -- Columna no existe, agregarla
                        ALTER TABLE TiposInventario ADD CuentaContable NVARCHAR(50) NULL
                    END

                    -- Tabla Articulos
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Articulos' AND xtype='U')
                    BEGIN
                        CREATE TABLE Articulos (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Codigo NVARCHAR(50) NOT NULL UNIQUE,
                            Nombre NVARCHAR(200) NOT NULL,
                            Descripcion NVARCHAR(500),
                            TipoInventarioId INT NOT NULL,
                            PrecioUnitario DECIMAL(18,2) NOT NULL DEFAULT 0,
                            CostoUnitario DECIMAL(18,2) NOT NULL DEFAULT 0,
                            PuntoReorden INT NOT NULL DEFAULT 0,
                            Activo BIT NOT NULL DEFAULT 1,
                            FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
                            FOREIGN KEY (TipoInventarioId) REFERENCES TiposInventario(Id)
                        )
                    END

                    -- Actualización Tabla Articulos (Si ya existe pero no tiene CostoUnitario)
                    IF EXISTS(SELECT * FROM sys.columns WHERE Name = N'CostoUnitario' AND Object_ID = Object_ID(N'Articulos'))
                    BEGIN
                        -- Columna existe
                        PRINT 'Columna CostoUnitario ya existe en Articulos'
                    END
                    ELSE
                    BEGIN
                        -- Columna no existe, agregarla
                        ALTER TABLE Articulos ADD CostoUnitario DECIMAL(18,2) NOT NULL DEFAULT 0
                    END

                    -- Tabla Almacenes
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Almacenes' AND xtype='U')
                    BEGIN
                        CREATE TABLE Almacenes (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Codigo NVARCHAR(20) NOT NULL UNIQUE,
                            Nombre NVARCHAR(100) NOT NULL,
                            Ubicacion NVARCHAR(200),
                            Telefono NVARCHAR(20),
                            Activo BIT NOT NULL DEFAULT 1
                        )
                    END

                    -- Tabla Existencias
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Existencias' AND xtype='U')
                    BEGIN
                        CREATE TABLE Existencias (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            ArticuloId INT NOT NULL,
                            AlmacenId INT NOT NULL,
                            CantidadDisponible INT NOT NULL DEFAULT 0,
                            FechaActualizacion DATETIME NOT NULL DEFAULT GETDATE(),
                            FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id),
                            FOREIGN KEY (AlmacenId) REFERENCES Almacenes(Id),
                            UNIQUE(ArticuloId, AlmacenId)
                        )
                    END

                    -- Tabla Transacciones
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Transacciones' AND xtype='U')
                    BEGIN
                        CREATE TABLE Transacciones (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            ArticuloId INT NOT NULL,
                            AlmacenId INT NOT NULL,
                            TipoTransaccion NVARCHAR(20) NOT NULL,
                            Cantidad INT NOT NULL,
                            CostoUnitario DECIMAL(18,2) NOT NULL DEFAULT 0,
                            Fecha DATETIME NOT NULL DEFAULT GETDATE(),
                            Observaciones NVARCHAR(500),
                            UsuarioId INT NOT NULL,
                            FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id),
                            FOREIGN KEY (AlmacenId) REFERENCES Almacenes(Id),
                            FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
                        )
                    END

                    -- Actualización Tabla Transacciones (Si ya existe pero no tiene CostoUnitario)
                    IF EXISTS(SELECT * FROM sys.columns WHERE Name = N'CostoUnitario' AND Object_ID = Object_ID(N'Transacciones'))
                    BEGIN
                        -- Columna existe
                        PRINT 'Columna CostoUnitario ya existe en Transacciones'
                    END
                    ELSE
                    BEGIN
                        -- Columna no existe, agregarla
                        ALTER TABLE Transacciones ADD CostoUnitario DECIMAL(18,2) NOT NULL DEFAULT 0
                    END

                    -- Insertar usuario admin por defecto si no existe
                    IF NOT EXISTS (SELECT * FROM Usuarios WHERE NombreUsuario = 'admin')
                    BEGIN
                        INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol, Activo)
                        VALUES ('admin', 'admin123', 'Administrador', 1)
                    END
                ";

                using (var command = new SqlCommand(createTablesSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
