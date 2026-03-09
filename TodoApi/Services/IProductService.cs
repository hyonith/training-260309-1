using TodoApi.Models;

namespace TodoApi.Services;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync(
        string? keyword,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int? maxStock,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, Product input, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductStatistics> GetStatisticsAsync(
        string? keyword,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int? maxStock,
        CancellationToken cancellationToken = default);
}
