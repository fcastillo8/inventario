using FluentAssertions;
using SistemaInventario.Data;
using SistemaInventario.Models;
using Xunit;

namespace SistemaInventario.Tests
{
    public class ArticuloRepositoryTests
    {
        private readonly ArticuloRepository _repository;

        public ArticuloRepositoryTests()
        {
            TestHelper.InitializeDatabase();
            _repository = new ArticuloRepository();
        }

        [Fact]
        public void Should_Insert_Article_With_Cost()
        {
            // Arrange
            var articulo = new Articulo
            {
                Codigo = "A001",
                Nombre = "Laptop Test",
                Descripcion = "Laptop Gaming",
                TipoInventarioId = 1, // Seeded by TestHelper
                PrecioUnitario = 1500m,
                CostoUnitario = 1200.50m,
                PuntoReorden = 5,
                Activo = true
            };

            // Act
            int id = _repository.Insertar(articulo);

            // Assert
            id.Should().BeGreaterThan(0);
            
            var inserted = _repository.ObtenerPorId(id);
            inserted.Should().NotBeNull();
            inserted.Nombre.Should().Be("Laptop Test");
            inserted.CostoUnitario.Should().Be(1200.50m); // Critical Requirement Check
        }

        [Fact]
        public void Should_Update_Article_Cost()
        {
            // Arrange
            var articulo = new Articulo
            {
                Codigo = "A002",
                Nombre = "Mouse",
                TipoInventarioId = 1,
                PrecioUnitario = 20,
                CostoUnitario = 10,
                PuntoReorden = 5
            };
            int id = _repository.Insertar(articulo);
            articulo.Id = id;

            // Act
            articulo.CostoUnitario = 15.00m;
            _repository.Actualizar(articulo);

            // Assert
            var updated = _repository.ObtenerPorId(id);
            updated.CostoUnitario.Should().Be(15.00m);
        }
    }
}
