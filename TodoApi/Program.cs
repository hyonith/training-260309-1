using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using TodoApi.Models;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 模擬資料庫使用記憶體
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("TodoList"));
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.MapType<Product>(() => new OpenApiSchema
    {
        Type = "object",
        Example = new OpenApiObject
        {
            ["id"] = new OpenApiInteger(1),
            ["name"] = new OpenApiString("Notebook Pro"),
            ["description"] = new OpenApiString("A5 hard cover"),
            ["price"] = new OpenApiDouble(99.9),
            ["stock"] = new OpenApiInteger(90)
        }
    });

    options.MapType<TodoItem>(() => new OpenApiSchema
    {
        Type = "object",
        Example = new OpenApiObject
        {
            ["id"] = new OpenApiInteger(1),
            ["title"] = new OpenApiString("Buy milk and bread"),
            ["description"] = new OpenApiString("2 bottles + 1 loaf"),
            ["isCompleted"] = new OpenApiBoolean(false),
            ["createdAtUtc"] = new OpenApiString("2026-03-09T00:00:00Z"),
            ["dueDateUtc"] = new OpenApiString("2026-03-10T00:00:00Z")
        }
    });

    options.MapType<ProductStatistics>(() => new OpenApiSchema
    {
        Type = "object",
        Example = new OpenApiObject
        {
            ["totalProducts"] = new OpenApiInteger(10),
            ["totalStock"] = new OpenApiInteger(420),
            ["averagePrice"] = new OpenApiDouble(258.5),
            ["totalInventoryValue"] = new OpenApiDouble(108570)
        }
    });

    options.MapType<WeatherResponse>(() => new OpenApiSchema
    {
        Type = "object",
        Example = new OpenApiObject
        {
            ["location"] = new OpenApiString("Taipei"),
            ["weatherDescription"] = new OpenApiString("Overcast"),
            ["todayForecast"] = new OpenApiString("Slight rain"),
            ["tomorrowForecast"] = new OpenApiString("Moderate rain")
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API V1");
        c.RoutePrefix = "swagger"; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
