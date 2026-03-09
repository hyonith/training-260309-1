using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodosControllerTests
{
    private readonly Mock<ITodoService> _serviceMock;
    private readonly TodosController _controller;

    public TodosControllerTests()
    {
        _serviceMock = new Mock<ITodoService>();
        _controller = new TodosController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithTodos()
    {
        List<TodoItem> todos = new()
        {
            new TodoItem { Id = 1, Title = "Task 1", IsCompleted = false }
        };

        _serviceMock
            .Setup(x => x.GetTodosAsync("task", false, null, null, "id", "asc", It.IsAny<CancellationToken>()))
            .ReturnsAsync(todos);

        ActionResult<IEnumerable<TodoItem>> actionResult = await _controller.GetAll("task", false, null, null, "id", "asc", CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        List<TodoItem> value = Assert.IsType<List<TodoItem>>(ok.Value);
        Assert.Single(value);
    }

    [Fact]
    public async Task GetById_WhenFound_ReturnsOk()
    {
        TodoItem todo = new() { Id = 3, Title = "Task", IsCompleted = true };

        _serviceMock
            .Setup(x => x.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(todo);

        ActionResult<TodoItem> actionResult = await _controller.GetById(3, CancellationToken.None);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        TodoItem value = Assert.IsType<TodoItem>(ok.Value);
        Assert.Equal(3, value.Id);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        _serviceMock
            .Setup(x => x.GetByIdAsync(404, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TodoItem?)null);

        ActionResult<TodoItem> actionResult = await _controller.GetById(404, CancellationToken.None);

        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Create_WhenValid_ReturnsCreatedAtAction()
    {
        TodoItem input = new() { Title = "Buy milk" };
        TodoItem created = new() { Id = 5, Title = "Buy milk" };

        _serviceMock
            .Setup(x => x.CreateAsync(input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        ActionResult<TodoItem> actionResult = await _controller.Create(input, CancellationToken.None);

        CreatedAtActionResult result = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(TodosController.GetById), result.ActionName);
    }

    [Fact]
    public async Task Create_WhenServiceThrowsArgumentException_ReturnsBadRequest()
    {
        TodoItem input = new() { Title = string.Empty };

        _serviceMock
            .Setup(x => x.CreateAsync(input, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Title is required."));

        ActionResult<TodoItem> actionResult = await _controller.Create(input, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(actionResult.Result);
    }

    [Fact]
    public async Task Update_WhenUpdated_ReturnsNoContent()
    {
        TodoItem input = new() { Title = "Task" };

        _serviceMock
            .Setup(x => x.UpdateAsync(1, input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        IActionResult result = await _controller.Update(1, input, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Update_WhenNotFound_ReturnsNotFound()
    {
        TodoItem input = new() { Title = "Task" };

        _serviceMock
            .Setup(x => x.UpdateAsync(999, input, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        IActionResult result = await _controller.Update(999, input, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_WhenServiceThrowsArgumentException_ReturnsBadRequest()
    {
        TodoItem input = new() { Title = string.Empty };

        _serviceMock
            .Setup(x => x.UpdateAsync(2, input, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Title is required."));

        IActionResult result = await _controller.Update(2, input, CancellationToken.None);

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
            .Setup(x => x.DeleteAsync(100, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        IActionResult result = await _controller.Delete(100, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
