using Microsoft.AspNetCore.Mvc;
using Challenge.Controllers;
using Challenge.Application.Interfaces;
using Challenge.Application.Dtos;
using Moq;

namespace Challenge.Tests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductsService> _serviceMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _serviceMock = new Mock<IProductsService>();
            _controller = new ProductsController(_serviceMock.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithList()
        {
            var list = new List<ProductListDto> { new ProductListDto(1, "Camiseta", 10m, 5, "Ropa") };
            _serviceMock.Setup(s => s.GetAll()).Returns(list);

            var actionResult = _controller.GetAll();

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(list, ok.Value);
            _serviceMock.Verify(s => s.GetAll(), Times.Once);
        }

        [Fact]
        public void GetById_Found_ReturnsOk()
        {
            var detail = new ProductDetailDto(1, "Camiseta", "desc", 10m, 5, "Ropa", new List<string> { "a.jpg" });
            _serviceMock.Setup(s => s.GetById(1)).Returns(detail);

            var actionResult = _controller.GetById(1);

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(detail, ok.Value);
            _serviceMock.Verify(s => s.GetById(1), Times.Once);
        }

        [Fact]
        public void GetById_NotFound_Returns404()
        {
            _serviceMock.Setup(s => s.GetById(99)).Returns((ProductDetailDto?)null);

            var actionResult = _controller.GetById(99);

            Assert.IsType<NotFoundResult>(actionResult.Result);
            _serviceMock.Verify(s => s.GetById(99), Times.Once);
        }

        [Fact]
        public void Search_EmptyName_ReturnsBadRequest()
        {
            var actionResult = _controller.Search("");
            var bad = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            Assert.Equal("El parámetro 'name' es requerido.", bad.Value);
        }

        [Fact]
        public void Search_ValidName_ReturnsOk()
        {
            var list = new List<ProductListDto> { new ProductListDto(1, "Camiseta", 10m, 5, "Ropa") };
            _serviceMock.Setup(s => s.Search("cam")).Returns(list);

            var actionResult = _controller.Search("cam");

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(list, ok.Value);
            _serviceMock.Verify(s => s.Search("cam"), Times.Once);
        }

        [Fact]
        public void GetByCategory_ReturnsOk()
        {
            var list = new List<ProductListDto> { new ProductListDto(2, "Zapatillas", 50m, 3, "Calzado") };
            _serviceMock.Setup(s => s.GetByCategory(2)).Returns(list);

            var actionResult = _controller.GetByCategory(2);

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(list, ok.Value);
            _serviceMock.Verify(s => s.GetByCategory(2), Times.Once);
        }

        [Fact]
        public void Create_Valid_ReturnsCreatedAtAction()
        {
            var dto = new CreateProductDto { Name = "Nuevo", Description = "desc", Price = 15m, Stock = 1, CategoryId = 1, Images = new List<string>() };
            var created = new ProductDetailDto(7, dto.Name, dto.Description ?? string.Empty, dto.Price, dto.Stock, "Categoria 1", dto.Images ?? new List<string>());

            _serviceMock.Setup(s => s.Create(It.IsAny<CreateProductDto>())).Returns(created);

            var actionResult = _controller.Create(dto);

            var createdAt = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            Assert.Equal(nameof(ProductsController.GetById), createdAt.ActionName);
            Assert.Equal(created, createdAt.Value);
            Assert.Equal(created.Id, (int)createdAt.RouteValues!["id"]);
            _serviceMock.Verify(s => s.Create(It.IsAny<CreateProductDto>()), Times.Once);
        }

        [Fact]
        public void Update_NullDto_ReturnsBadRequest()
        {
            var actionResult = _controller.Update(1, null!);
            Assert.IsType<BadRequestResult>(actionResult.Result);
        }

        [Fact]
        public void Update_NotFound_Returns404()
        {
            _serviceMock.Setup(s => s.Update(5, It.IsAny<UpdateProductDto>())).Returns((ProductDetailDto?)null);

            var actionResult = _controller.Update(5, new UpdateProductDto { Name = "x" });

            Assert.IsType<NotFoundResult>(actionResult.Result);
            _serviceMock.Verify(s => s.Update(5, It.IsAny<UpdateProductDto>()), Times.Once);
        }

        [Fact]
        public void Update_Found_ReturnsOk()
        {
            var updated = new ProductDetailDto(5, "Modified", "desc", 30m, 4, "Ropa", new List<string>());
            _serviceMock.Setup(s => s.Update(5, It.IsAny<UpdateProductDto>())).Returns(updated);

            var actionResult = _controller.Update(5, new UpdateProductDto { Name = "Modified" });

            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            Assert.Equal(updated, ok.Value);
            _serviceMock.Verify(s => s.Update(5, It.IsAny<UpdateProductDto>()), Times.Once);
        }

        [Fact]
        public void Delete_NotFound_Returns404()
        {
            _serviceMock.Setup(s => s.Delete(9)).Returns(false);

            var actionResult = _controller.Delete(9);

            Assert.IsType<NotFoundResult>(actionResult);
            _serviceMock.Verify(s => s.Delete(9), Times.Once);
        }

        [Fact]
        public void Delete_Existing_ReturnsNoContent()
        {
            _serviceMock.Setup(s => s.Delete(2)).Returns(true);

            var actionResult = _controller.Delete(2);

            Assert.IsType<NoContentResult>(actionResult);
            _serviceMock.Verify(s => s.Delete(2), Times.Once);
        }
    }
}