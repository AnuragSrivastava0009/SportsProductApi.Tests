using Microsoft.AspNetCore.Mvc;
using Moq;
using SportsProductApi.Controllers;
using SportsProductApi.DTO;
using SportsProductApi.Interfaces;
using SportsProductApi.Models;

namespace SportsProductApi.Tests
{
    public class ProductsControllerTests
    {
        private readonly ProductsController _controller;
        private readonly Mock<IProductService> _mockService;

        public ProductsControllerTests()
        {
            _mockService = new Mock<IProductService>();
            _controller = new ProductsController(_mockService.Object);
        }

        [Fact]
        public async Task Create_ValidProduct_ReturnsCreatedAtAction()
        {
            var productDto = new ProductCreateDTO
            {
                Name = "Cricket Bat",
                Price = 2499,
                StockAvailable = 20,
                Description = "Kookaburra English Willow",
                Category = "Cricket",
                Brand = "SG",
                Player = "Virat Kohli"
            };

            var createdProduct = new Product
            {
                ProductId = "101",
                Name = productDto.Name,
                Price = productDto.Price,
                StockAvailable = productDto.StockAvailable,
                Description = productDto.Description,
                Category = productDto.Category,
                Brand = productDto.Brand,
                Player = productDto.Player
            };

            _mockService
                .Setup(s => s.CreateProductAsync(It.IsAny<Product>()))
                .ReturnsAsync(createdProduct);

            var result = await _controller.Create(productDto);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnedProduct = Assert.IsType<Product>(createdAtActionResult.Value);
            Assert.Equal("101", returnedProduct.ProductId);
        }

        [Fact]
        public async Task GetAll_ReturnsListOfProducts()
        {
            var products = new List<Product>
            {
                new Product { ProductId = "101", Name = "Cricket Bat" },
                new Product { ProductId = "102", Name = "Tennis Racket" }
            };

            _mockService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(products);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<List<Product>>(okResult.Value);
            Assert.Equal(2, returned.Count);
        }

        [Fact]
        public async Task GetById_ProductExists_ReturnsProduct()
        {
            var product = new Product { ProductId = "101", Name = "Cricket Bat" };
            _mockService.Setup(s => s.GetProductByIdAsync("101")).ReturnsAsync(product);

            var result = await _controller.GetById("101");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Product>(okResult.Value);
            Assert.Equal("101", returned.ProductId);
        }

        [Fact]
        public async Task GetById_ProductNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetProductByIdAsync("999")).ReturnsAsync((Product)null!);

            var result = await _controller.GetById("999");

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_ProductExists_ReturnsUpdatedProduct()
        {
            var updated = new Product
            {
                ProductId = "101",
                Name = "Updated Bat",
                Price = 1999
            };

            _mockService
                .Setup(s => s.UpdateProductAsync("101", updated))
                .ReturnsAsync(updated);

            var result = await _controller.Update("101", updated);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Product>(okResult.Value);
            Assert.Equal("Updated Bat", returned.Name);
        }

        [Fact]
        public async Task Update_ProductNotFound_ReturnsNotFound()
        {
            var updated = new Product { ProductId = "999", Name = "Not Found" };

            _mockService
                .Setup(s => s.UpdateProductAsync("999", updated))
                .ReturnsAsync((Product)null!);

            var result = await _controller.Update("999", updated);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ProductExists_ReturnsOk()
        {
            _mockService.Setup(s => s.DeleteProductAsync("101")).ReturnsAsync(true);

            var result = await _controller.Delete("101");

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Delete_ProductNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.DeleteProductAsync("999")).ReturnsAsync(false);

            var result = await _controller.Delete("999");

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DecrementStock_ValidRequest_ReturnsUpdatedProduct()
        {
            var product = new Product { ProductId = "101", StockAvailable = 15 };

            _mockService
                .Setup(s => s.DecrementStockAsync("101", 5))
                .ReturnsAsync(product);

            var result = await _controller.DecrementStock("101", 5);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Product>(okResult.Value);
            Assert.Equal("101", returned.ProductId);
        }

        [Fact]
        public async Task DecrementStock_InvalidRequest_ReturnsBadRequest()
        {
            _mockService
                .Setup(s => s.DecrementStockAsync("101", 100))
                .ReturnsAsync((Product)null!);

            var result = await _controller.DecrementStock("101", 100);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid stock decrement request", badRequest.Value);
        }

        [Fact]
        public async Task AddToStock_ProductExists_ReturnsUpdatedProduct()
        {
            var product = new Product { ProductId = "101", StockAvailable = 25 };

            _mockService
                .Setup(s => s.AddToStockAsync("101", 10))
                .ReturnsAsync(product);

            var result = await _controller.AddToStock("101", 10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Product>(okResult.Value);
            Assert.Equal(25, returned.StockAvailable);
        }

        [Fact]
        public async Task AddToStock_ProductNotFound_ReturnsNotFound()
        {
            _mockService
                .Setup(s => s.AddToStockAsync("999", 10))
                .ReturnsAsync((Product)null!);

            var result = await _controller.AddToStock("999", 10);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
