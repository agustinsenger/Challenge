using Moq;
using Microsoft.Extensions.Logging;
using Challenge.Application.Dtos;
using Challenge.Application.Interfaces;
using Challenge.Domain.Models;
using Challenge.Infrastructure.Services;

namespace Challenge.Tests
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly Mock<ILogger<ProductsService>> _loggerMock;
        private readonly ProductsService _service;

        public ProductsServiceTests()
        {
            _repoMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductsService>>();
            _service = new ProductsService(_repoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsMappedList()
        {
            var entities = new List<Product>
            {
                new Product { Id = 1, Name = "Camiseta", Description = "desc", Price = 10m, Stock = 5, CategoryId = 1, Category = "Ropa", Images = new List<string> { "a.jpg" } },
                new Product { Id = 2, Name = "Pantalon", Description = "desc2", Price = 20m, Stock = 3, CategoryId = 1, Category = "Ropa", Images = new List<string>() }
            };
            _repoMock.Setup(r => r.GetAll()).Returns(entities);

            var result = _service.GetAll().ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(entities[0].Id, result[0].Id);
            Assert.Equal(entities[1].Name, result[1].Name);

            _repoMock.Verify(r => r.GetAll(), Times.Once);
        }

        [Fact]
        public void GetAll_RepositoryThrows_LogsAndRethrows()
        {
            _repoMock.Setup(r => r.GetAll()).Throws(new InvalidOperationException("fail"));

            var ex = Assert.Throws<InvalidOperationException>(() => _service.GetAll().ToList());

            Assert.Equal("fail", ex.Message);
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(e => e is InvalidOperationException && e.Message == "fail"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void GetById_Existing_ReturnsDetail()
        {
            var entity = new Product { Id = 1, Name = "Camiseta", Description = "desc", Price = 10m, Stock = 5, CategoryId = 1, Category = "Ropa", Images = new List<string> { "a.jpg" } };
            _repoMock.Setup(r => r.GetById(1)).Returns(entity);

            var result = _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(entity.Id, result!.Id);
            Assert.Equal(entity.Description, result.Description);
            Assert.Equal(entity.Images, result.Images);

            _repoMock.Verify(r => r.GetById(1), Times.Once);
        }

        [Fact]
        public void GetById_NotFound_ReturnsNull()
        {
            _repoMock.Setup(r => r.GetById(It.IsAny<int>())).Returns((Product?)null);

            var result = _service.GetById(99);

            Assert.Null(result);
            _repoMock.Verify(r => r.GetById(99), Times.Once);
        }

        [Fact]
        public void Search_EmptyName_ReturnsEmptyAndDoesNotCallRepository()
        {
            var result = _service.Search("   ");
            Assert.Empty(result);
            _repoMock.Verify(r => r.Search(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Search_ValidName_CallsRepositoryAndMaps()
        {
            var entities = new List<Product>
            {
                new Product { Id = 1, Name = "Camiseta", Description = "desc", Price = 10m, Stock = 5, CategoryId = 1, Category = "Ropa", Images = new List<string>() }
            };
            _repoMock.Setup(r => r.Search("Cam")).Returns(entities);

            var result = _service.Search("Cam").ToList();

            Assert.Single(result);
            Assert.Equal(entities[0].Id, result[0].Id);
            _repoMock.Verify(r => r.Search("Cam"), Times.Once);
        }

        [Fact]
        public void GetByCategory_CallsRepositoryAndMaps()
        {
            var entities = new List<Product>
            {
                new Product { Id = 3, Name = "Zapatillas", Description = "desc", Price = 50m, Stock = 2, CategoryId = 2, Category = "Calzado", Images = new List<string>() }
            };
            _repoMock.Setup(r => r.GetByCategory(2)).Returns(entities);

            var result = _service.GetByCategory(2).ToList();

            Assert.Single(result);
            Assert.Equal(3, result[0].Id);
            _repoMock.Verify(r => r.GetByCategory(2), Times.Once);
        }

        [Fact]
        public void Create_CallsRepositoryAndReturnsDetail()
        {
            var createDto = new CreateProductDto
            {
                Name = "Nuevo",
                Description = "desc",
                Price = 12.5m,
                Stock = 2,
                CategoryId = 3,
                Category = null,
                Images = new List<string> { "img.jpg" }
            };

            Product? captured = null;
            var createdEntity = new Product
            {
                Id = 10,
                Name = createDto.Name,
                Description = createDto.Description ?? string.Empty,
                Price = createDto.Price,
                Stock = createDto.Stock,
                CategoryId = createDto.CategoryId,
                Category = $"Categoria {createDto.CategoryId}",
                Images = new List<string>(createDto.Images ?? Array.Empty<string>())
            };

            _repoMock.Setup(r => r.Add(It.IsAny<Product>()))
                     .Callback<Product>(e => captured = e)
                     .Returns(createdEntity);

            var result = _service.Create(createDto);

            Assert.NotNull(result);
            Assert.Equal(createdEntity.Id, result.Id);
            Assert.Equal(createdEntity.Name, result.Name);

            Assert.NotNull(captured);
            Assert.Equal(createDto.Name, captured!.Name);
            Assert.Equal(createDto.Price, captured.Price);
            Assert.Equal(createDto.Stock, captured.Stock);
            Assert.Equal(createDto.CategoryId, captured.CategoryId);
            Assert.Equal(createDto.Images?.ToList() ?? new List<string>(), captured.Images);

            _repoMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public void Create_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Create(null!));
        }

        [Fact]
        public void Create_RepositoryThrows_LogsAndRethrows()
        {
            var createDto = new CreateProductDto
            {
                Name = "X",
                Price = 1m,
                Stock = 1,
                CategoryId = 1
            };

            _repoMock.Setup(r => r.Add(It.IsAny<Product>())).Throws(new Exception("disk full"));

            var ex = Assert.Throws<Exception>(() => _service.Create(createDto));
            Assert.Equal("disk full", ex.Message);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(e => e is Exception && e.Message == "disk full"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void Update_ExistingEntity_ReturnsUpdated()
        {
            var existing = new Product
            {
                Id = 5,
                Name = "Old",
                Description = "old",
                Price = 20m,
                Stock = 10,
                CategoryId = 2,
                Category = "Calzado",
                Images = new List<string> { "old.jpg" }
            };
            _repoMock.Setup(r => r.GetById(5)).Returns(existing);

            var dto = new UpdateProductDto
            {
                Name = "New",
                Description = null,
                Price = 25m,
                Stock = 12,
                CategoryId = null,
                Category = null,
                Images = null
            };

            Product? passed = null;
            _repoMock.Setup(r => r.Update(It.IsAny<Product>()))
                     .Callback<Product>(e => passed = e)
                     .Returns((Product e) => e);

            var result = _service.Update(5, dto);

            Assert.NotNull(result);
            Assert.Equal(5, result!.Id);
            Assert.Equal("New", result.Name);
            Assert.Equal(25m, result.Price);
            Assert.Equal(12, result.Stock);

            Assert.NotNull(passed);
            Assert.Equal("New", passed!.Name);
            Assert.Equal("old", passed.Description);

            _repoMock.Verify(r => r.GetById(5), Times.Once);
            _repoMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public void Update_RepositoryUpdateReturnsNull_ReturnsNull()
        {
            var existing = new Product
            {
                Id = 6,
                Name = "Exist",
                Description = "d",
                Price = 5m,
                Stock = 5,
                CategoryId = 1,
                Category = "C"
            };
            _repoMock.Setup(r => r.GetById(6)).Returns(existing);
            _repoMock.Setup(r => r.Update(It.IsAny<Product>())).Returns((Product?)null);

            var dto = new UpdateProductDto { Name = "NewName" };

            var result = _service.Update(6, dto);
            Assert.Null(result);

            _repoMock.Verify(r => r.GetById(6), Times.Once);
            _repoMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public void Update_NotFound_ReturnsNull()
        {
            _repoMock.Setup(r => r.GetById(It.IsAny<int>())).Returns((Product?)null);

            var result = _service.Update(99, new UpdateProductDto { Name = "x" });

            Assert.Null(result);
            _repoMock.Verify(r => r.GetById(99), Times.Once);
            _repoMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public void Update_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Update(1, null!));
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            _repoMock.Setup(r => r.Delete(3)).Returns(true);

            var result = _service.Delete(3);

            Assert.True(result);
            _repoMock.Verify(r => r.Delete(3), Times.Once);
        }

        [Fact]
        public void Delete_NotExisting_ReturnsFalse()
        {
            _repoMock.Setup(r => r.Delete(4)).Returns(false);

            var result = _service.Delete(4);

            Assert.False(result);
            _repoMock.Verify(r => r.Delete(4), Times.Once);
        }

        [Fact]
        public void Delete_RepositoryThrows_LogsAndRethrows()
        {
            _repoMock.Setup(r => r.Delete(7)).Throws(new Exception("io"));

            var ex = Assert.Throws<Exception>(() => _service.Delete(7));
            Assert.Equal("io", ex.Message);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(e => e is Exception && e.Message == "io"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}