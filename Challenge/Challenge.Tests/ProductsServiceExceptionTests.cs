using Moq;
using Microsoft.Extensions.Logging;
using Challenge.Application.Interfaces;
using Challenge.Domain.Models;
using Challenge.Infrastructure.Services;

namespace Challenge.Tests
{
    public class ProductsServiceExceptionTests
    {
        [Fact]
        public void GetAll_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("disk failure");
            repoMock.Setup(r => r.GetAll()).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var thrown = Assert.Throws<IOException>(() => service.GetAll());

            // Verifica que se relanzó la excepción original
            Assert.Same(ex, thrown);

            // Verifica que se registró el error (log error).
            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al obtener la lista")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void GetById_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("fail");
            repoMock.Setup(r => r.GetById(1)).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var thrown = Assert.Throws<IOException>(() => service.GetById(1));

            Assert.Same(ex, thrown);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al obtener el producto")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void Search_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("fail");
            repoMock.Setup(r => r.Search("term")).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var thrown = Assert.Throws<IOException>(() => service.Search("term"));

            Assert.Same(ex, thrown);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al buscar productos")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void Create_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("fail");
            repoMock.Setup(r => r.Add(It.IsAny<Product>())).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var dto = new Challenge.Application.Dtos.CreateProductDto
            {
                Name = "x",
                Price = 1m,
                Stock = 1,
                CategoryId = 1
            };

            var thrown = Assert.Throws<IOException>(() => service.Create(dto));

            Assert.Same(ex, thrown);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al crear el producto")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void Update_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("fail");

            // Asegurar que GetById devuelva un producto para que el servicio intente Update.
            var existing = new Product { Id = 1, Name = "x", Description = "d", Price = 1m, Stock = 1, CategoryId = 1, Category = "c", Images = new List<string>() };
            repoMock.Setup(r => r.GetById(1)).Returns(existing);
            repoMock.Setup(r => r.Update(It.IsAny<Product>())).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var dto = new Challenge.Application.Dtos.UpdateProductDto { Name = "y" };

            var thrown = Assert.Throws<IOException>(() => service.Update(1, dto));

            Assert.Same(ex, thrown);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al actualizar el producto")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public void Delete_WhenRepositoryThrows_LogsAndRethrows()
        {
            var repoMock = new Mock<IProductRepository>();
            var loggerMock = new Mock<ILogger<ProductsService>>();
            var ex = new IOException("fail");
            repoMock.Setup(r => r.Delete(1)).Throws(ex);

            var service = new ProductsService(repoMock.Object, loggerMock.Object);

            var thrown = Assert.Throws<IOException>(() => service.Delete(1));

            Assert.Same(ex, thrown);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error al eliminar el producto")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}