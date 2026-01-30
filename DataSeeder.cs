using SistemaInventario.Data;
using SistemaInventario.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace SistemaInventario
{
    public static class DataSeeder
    {
        public static void Seed()
        {
            var tipoRepo = new TipoInventarioRepository();
            var articuloRepo = new ArticuloRepository();
            var almacenRepo = new AlmacenRepository();

            try
            {
                // 1. Tipos de Inventario
                if (!tipoRepo.ObtenerTodos().Any())
                {
                    tipoRepo.Insertar(new TipoInventario { Codigo = "MP", Nombre = "Materia Prima", Descripcion = "Materiales básicos para producción", CuentaContable = "110501", Activo = true });
                    tipoRepo.Insertar(new TipoInventario { Codigo = "PT", Nombre = "Producto Terminado", Descripcion = "Productos listos para la venta", CuentaContable = "110502", Activo = true });
                    tipoRepo.Insertar(new TipoInventario { Codigo = "SUM", Nombre = "Suministros", Descripcion = "Artículos de oficina y consumo interno", CuentaContable = "110503", Activo = true });
                }

                // 2. Almacenes
                if (!almacenRepo.ObtenerTodos().Any())
                {
                    almacenRepo.Insertar(new Almacen { Codigo = "ALM-01", Nombre = "Almacén Central", Ubicacion = "Sede Principal Edificio A", Telefono = "809-555-0001", Activo = true });
                    almacenRepo.Insertar(new Almacen { Codigo = "ALM-02", Nombre = "Almacén Norte", Ubicacion = "Zona Industrial Norte", Telefono = "809-555-0002", Activo = true });
                }

                // 3. Artículos (si hay tipos)
                var tipos = tipoRepo.ObtenerTodos().ToList();
                if (tipos.Any() && !articuloRepo.ObtenerTodos().Any())
                {
                    var ptId = tipos.First(t => t.Codigo == "PT").Id;
                    var mpId = tipos.First(t => t.Codigo == "MP").Id;
                    var sumId = tipos.First(t => t.Codigo == "SUM").Id;

                    articuloRepo.Insertar(new Articulo 
                    { 
                        Codigo = "LP001", Nombre = "Laptop Dell Latitude", Descripcion = "i7, 16GB RAM, 512GB SSD", 
                        TipoInventarioId = ptId, PrecioUnitario = 1200, CostoUnitario = 900, 
                        PuntoReorden = 5, Activo = true, FechaCreacion = DateTime.Now 
                    });

                    articuloRepo.Insertar(new Articulo 
                    { 
                        Codigo = "MN001", Nombre = "Monitor Samsung 24\"", Descripcion = "Full HD, IPS", 
                        TipoInventarioId = ptId, PrecioUnitario = 250, CostoUnitario = 180, 
                        PuntoReorden = 10, Activo = true, FechaCreacion = DateTime.Now 
                    });

                    articuloRepo.Insertar(new Articulo 
                    { 
                        Codigo = "HR001", Nombre = "Hierro Corrugado 3/8", Descripcion = "Varilla para construcción", 
                        TipoInventarioId = mpId, PrecioUnitario = 15, CostoUnitario = 10, 
                        PuntoReorden = 100, Activo = true, FechaCreacion = DateTime.Now 
                    });

                    articuloRepo.Insertar(new Articulo 
                    { 
                        Codigo = "OF001", Nombre = "Resma Papel Bond", Descripcion = "Papel 8.5 x 11", 
                        TipoInventarioId = sumId, PrecioUnitario = 8, CostoUnitario = 5, 
                        PuntoReorden = 20, Activo = true, FechaCreacion = DateTime.Now 
                    });
                }
            }
            catch (Exception ex)
            {
                // Silencioso en producción, pero útil para depuración básica
                Console.WriteLine($"Error al sembrar datos: {ex.Message}");
            }
        }
    }
}
