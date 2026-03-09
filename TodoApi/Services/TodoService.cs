using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext _context;

    public TodoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoItem>> GetTodosAsync(
        string? keyword,
        bool? isCompleted,
        DateTime? dueFromUtc,
        DateTime? dueToUtc,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TodoItem> query = BuildFilteredQuery(keyword, isCompleted, dueFromUtc, dueToUtc);
        query = ApplySorting(query, sortBy, sortOrder);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TodoItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<TodoItem> CreateAsync(TodoItem input, CancellationToken cancellationToken = default)
    {
        ValidateTodo(input);

        TodoItem todo = new()
        {
            Title = input.Title.Trim(),
            Description = input.Description,
            IsCompleted = input.IsCompleted,
            DueDateUtc = input.DueDateUtc,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.TodoItems.Add(todo);
        await _context.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task<bool> UpdateAsync(int id, TodoItem input, CancellationToken cancellationToken = default)
    {
        ValidateTodo(input);

        TodoItem? todo = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        todo.Title = input.Title.Trim();
        todo.Description = input.Description;
        todo.IsCompleted = input.IsCompleted;
        todo.DueDateUtc = input.DueDateUtc;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        TodoItem? todo = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        _context.TodoItems.Remove(todo);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private IQueryable<TodoItem> BuildFilteredQuery(string? keyword, bool? isCompleted, DateTime? dueFromUtc, DateTime? dueToUtc)
    {
        IQueryable<TodoItem> query = _context.TodoItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string term = keyword.Trim();
            query = query.Where(x => x.Title.Contains(term) || (x.Description != null && x.Description.Contains(term)));
        }

        if (isCompleted.HasValue)
        {
            query = query.Where(x => x.IsCompleted == isCompleted.Value);
        }

        if (dueFromUtc.HasValue)
        {
            query = query.Where(x => x.DueDateUtc.HasValue && x.DueDateUtc.Value >= dueFromUtc.Value);
        }

        if (dueToUtc.HasValue)
        {
            query = query.Where(x => x.DueDateUtc.HasValue && x.DueDateUtc.Value <= dueToUtc.Value);
        }

        return query;
    }

    private static IQueryable<TodoItem> ApplySorting(IQueryable<TodoItem> query, string? sortBy, string? sortOrder)
    {
        bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        return sortBy?.ToLowerInvariant() switch
        {
            "title" => desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            "createdat" => desc ? query.OrderByDescending(x => x.CreatedAtUtc) : query.OrderBy(x => x.CreatedAtUtc),
            "duedate" => desc
                ? query.OrderByDescending(x => x.DueDateUtc ?? DateTime.MinValue)
                : query.OrderBy(x => x.DueDateUtc ?? DateTime.MaxValue),
            _ => desc ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
        };
    }

    private static void ValidateTodo(TodoItem input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new ArgumentException("Title is required.");
        }
    }
}
