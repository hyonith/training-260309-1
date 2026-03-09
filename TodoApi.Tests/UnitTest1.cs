using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _serviceMock;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _serviceMock = new Mock<IProductService>();
        _controller = new ProductsController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithProducts()
    {
        List<Product> products = new()
        {
            new Product { Id = 1, Name = "A", Price = 100, Stock = 10 }
        };

        _serviceMock
            .Setup(x => x.GetProductsAsync("a", 10, 200, 1, 99, "price", "asc", It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        ActionResult<IEnumerable<Product>> actionResult = await _controller.GetAll("a", 10, 200, 1, 99, "price", "asc", CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        List<Product> value = Assert.IsType<List<Product>>(ok.Value);
        Assert.Single(value);
    }

    [Fact]
    public async Task GetSummary_ReturnsOkWithSummary()
    {
        ProductStatistics summary = new()
        {
            TotalProducts = 2,
            TotalStock = 20,
            AveragePrice = 50,
            TotalInventoryValue = 1000
        };

        _serviceMock
            .Setup(x => x.GetStatisticsAsync("k", 1, 9, 2, 8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);

        ActionResult<ProductStatistics> actionResult = await _controller.GetSummary("k", 1, 9, 2, 8, CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        ProductStatistics value = Assert.IsType<ProductStatistics>(ok.Value);
        Assert.Equal(2, value.TotalProducts);
    }

    [Fact]
    public async Task GetById_WhenFound_ReturnsOk()
    {
        Product product = new() { Id = 2, Name = "Mouse", Price = 200, Stock = 5 };

        _serviceMock
            .Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        ActionResult<Product> actionResult = await _controller.GetById(2, CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        Product value = Assert.IsType<Product>(ok.Value);
        Assert.Equal(2, value.Id);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        _serviceMock
            .Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        ActionResult<Product> actionResult = await _controller.GetById(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Create_WhenValid_ReturnsCreatedAtAction()
    {
        Product input = new() { Name = "Keyboard", Price = 900, Stock = 3 };
        Product created = new() { Id = 10, Name = "Keyboard", Price = 900, Stock = 3 };

        _serviceMock
            .Setup(x => x.CreateAsync(input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        ActionResult<Product> actionResult = await _controller.Create(input, CancellationToken.None);

        CreatedAtActionResult result = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(ProductsController.GetById), result.ActionName);
        Product value = Assert.IsType<Product>(result.Value);
        Assert.Equal(10, value.Id);
    }

    [Fact]
    public async Task Create_WhenServiceThrowsArgumentException_ReturnsBadRequest()
    {
        Product input = new() { Name = string.Empty, Price = 0, Stock = 0 };

        _serviceMock
            .Setup(x => x.CreateAsync(input, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Product name is required."));

        ActionResult<Product> actionResult = await _controller.Create(input, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
    }

    [Fact]
    public async Task Update_WhenUpdated_ReturnsNoContent()
    {
        Product input = new() { Name = "Notebook", Price = 100, Stock = 9 };

        _serviceMock
            .Setup(x => x.UpdateAsync(5, input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        IActionResult result = await _controller.Update(5, input, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_WhenNotFound_ReturnsNotFound()
    {
        Product input = new() { Name = "Notebook", Price = 100, Stock = 9 };

        _serviceMock
            .Setup(x => x.UpdateAsync(404, input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        IActionResult result = await _controller.Update(404, input, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_WhenServiceThrowsArgumentException_ReturnsBadRequest()
    {
        Product input = new() { Name = "Notebook", Price = -1, Stock = 9 };

        _serviceMock
            .Setup(x => x.UpdateAsync(3, input, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Price cannot be negative."));

        IActionResult result = await _controller.Update(3, input, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WhenDeleted_ReturnsNoContent()
    {
        _serviceMock
            .Setup(x => x.DeleteAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        IActionResult result = await _controller.Delete(1, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenNotFound_ReturnsNotFound()
    {
        _serviceMock
            .Setup(x => x.DeleteAsync(1000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        IActionResult result = await _controller.Delete(1000, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}