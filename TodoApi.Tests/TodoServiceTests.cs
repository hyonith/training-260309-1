using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    [Fact]
    public async Task GetTodosAsync_WithFilterAndSort_ReturnsExpectedItems()
    {
        using AppDbContext context = CreateContext();
        context.TodoItems.AddRange(
            new TodoItem { Title = "Buy milk", Description = "market", IsCompleted = false, DueDateUtc = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc), CreatedAtUtc = new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc) },
            new TodoItem { Title = "Do report", Description = "office", IsCompleted = true, DueDateUtc = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc), CreatedAtUtc = new DateTime(2026, 3, 9, 1, 0, 0, DateTimeKind.Utc) },
            new TodoItem { Title = "Buy bread", Description = "market", IsCompleted = false, DueDateUtc = new DateTime(2026, 3, 12, 0, 0, 0, DateTimeKind.Utc), CreatedAtUtc = new DateTime(2026, 3, 9, 2, 0, 0, DateTimeKind.Utc) }
        );
        await context.SaveChangesAsync();

        ITodoService service = new TodoService(context);

        List<TodoItem> result = await service.GetTodosAsync(
            keyword: "Buy",
            isCompleted: false,
            dueFromUtc: new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc),
            dueToUtc: new DateTime(2026, 3, 12, 0, 0, 0, DateTimeKind.Utc),
            sortBy: "dueDate",
            sortOrder: "desc",
            cancellationToken: CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal("Buy bread", result[0].Title);
        Assert.Equal("Buy milk", result[1].Title);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyTitle_ThrowsArgumentException()
    {
        using AppDbContext context = CreateContext();
        ITodoService service = new TodoService(context);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new TodoItem { Title = "  " }, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_WhenTodoNotFound_ReturnsFalse()
    {
        using AppDbContext context = CreateContext();
        ITodoService service = new TodoService(context);

        bool updated = await service.UpdateAsync(999, new TodoItem { Title = "x" }, CancellationToken.None);

        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_WhenTodoExists_ReturnsTrueAndDeletes()
    {
        using AppDbContext context = CreateContext();
        TodoItem todo = new() { Title = "Task to remove" };
        context.TodoItems.Add(todo);
        await context.SaveChangesAsync();

        ITodoService service = new TodoService(context);

        bool deleted = await service.DeleteAsync(todo.Id, CancellationToken.None);
        TodoItem? stillExists = await context.TodoItems.FirstOrDefaultAsync(x => x.Id == todo.Id);

        Assert.True(deleted);
        Assert.Null(stillExists);
    }

    private static AppDbContext CreateContext()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TodoServiceTests-{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}
