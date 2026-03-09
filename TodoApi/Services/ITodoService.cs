using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<List<TodoItem>> GetTodosAsync(
        string? keyword,
        bool? isCompleted,
        DateTime? dueFromUtc,
        DateTime? dueToUtc,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken = default);

    Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TodoItem> CreateAsync(TodoItem input, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, TodoItem input, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
