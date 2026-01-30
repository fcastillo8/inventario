using FluentAssertions;
using SistemaInventario.Data;
using SistemaInventario.Models;
using Xunit;

namespace SistemaInventario.Tests
{
    public class TransaccionRepositoryTests
    {
        private readonly TransaccionRepository _repository;
        private readonly ArticuloRepository _articuloRepository;
        private readonly ExistenciaRepository _existenciaRepository;

        public TransaccionRepositoryTests()
        {
            TestHelper.InitializeDatabase();
            _repository = new TransaccionRepository();
            _articuloRepository = new ArticuloRepository();
            _existenciaRepository = new ExistenciaRepository();
        }

        [Fact]
        public void Should_Register_Input_And_Increase_Stock()
        {
            // Arrange
            // 1. Create Article & Warehouse (Warehouse seeded as Id=1)
            var articuloId = _articuloRepository.Insertar(new Articulo 
            { 
                Codigo = "T001", 
                Nombre = "Test Item", 
                TipoInventarioId = 1,
                CostoUnitario = 50 
            });

            var transaccion = new Transaccion
            {
                ArticuloId = articuloId,
                AlmacenId = 1, // MAIN Warehouse
                TipoTransaccion = "Entrada",
                Cantidad = 10,
                CostoUnitario = 50,
                UsuarioId = 1, // Admin default
                Observaciones = "Initial Stock"
            };

            // Act
            int id = _repository.Insertar(transaccion);

            // Assert
            id.Should().BeGreaterThan(0);

            // Verify Stock Updated
            var stock = _existenciaRepository.ObtenerPorArticuloAlmacen(articuloId, 1);
            stock.Should().NotBeNull();
            stock.CantidadDisponible.Should().Be(10);
        }

        [Fact]
        public void Should_Store_Transaction_Cost()
        {
            // Arrange
            var articuloId = _articuloRepository.Insertar(new Articulo 
            { 
                Codigo = "T002", 
                Nombre = "Cost Item", 
                TipoInventarioId = 1,
                CostoUnitario = 100 
            });

            var transaccion = new Transaccion
            {
                ArticuloId = articuloId,
                AlmacenId = 1,
                TipoTransaccion = "Entrada",
                Cantidad = 5,
                CostoUnitario = 100, // Explicit cost
                UsuarioId = 1
            };

            // Act
            int id = _repository.Insertar(transaccion);

            // Assert
            var stored = _repository.ObtenerTodas().FirstOrDefault(t => t.Id == id);
            stored.Should().NotBeNull();
            stored.CostoUnitario.Should().Be(100);
            stored.CostoTotal.Should().Be(500); // 5 * 100 (Calculated via SQL Query in Repository)
        }
    }
}
