using Microsoft.EntityFrameworkCore;

namespace TodoApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        WeatherForecasts = Set<WeatherForecast>();
        Products = Set<Product>();
        TodoItems = Set<TodoItem>();
    }

    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<TodoItem> TodoItems { get; set; }
}