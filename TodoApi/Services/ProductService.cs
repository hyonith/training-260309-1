using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetProductsAsync(
        string? keyword,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int? maxStock,
        string? sortBy,
        string? sortOrder,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = BuildFilteredQuery(keyword, minPrice, maxPrice, minStock, maxStock);
        query = ApplySorting(query, sortBy, sortOrder);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ValidateProduct(product);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(int id, Product input, CancellationToken cancellationToken = default)
    {
        ValidateProduct(input);

        Product? product = await _context.Products.FindAsync(new object[] { id }, cancellationToken);
        if (product is null)
        {
            return false;
        }

        product.Name = input.Name;
        product.Description = input.Description;
        product.Price = input.Price;
        product.Stock = input.Stock;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Product? product = await _context.Products.FindAsync(new object[] { id }, cancellationToken);
        if (product is null)
        {
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<ProductStatistics> GetStatisticsAsync(
        string? keyword,
        decimal? minPrice,
        decimal? maxPrice,
        int? minStock,
        int? maxStock,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = BuildFilteredQuery(keyword, minPrice, maxPrice, minStock, maxStock);

        List<Product> products = await query.AsNoTracking().ToListAsync(cancellationToken);
        int totalProducts = products.Count;
        int totalStock = products.Sum(x => x.Stock);
        decimal totalInventoryValue = products.Sum(x => x.Price * x.Stock);
        decimal averagePrice = totalProducts == 0 ? 0m : products.Average(x => x.Price);

        return new ProductStatistics
        {
            TotalProducts = totalProducts,
            TotalStock = totalStock,
            AveragePrice = decimal.Round(averagePrice, 2),
            TotalInventoryValue = decimal.Round(totalInventoryValue, 2)
        };
    }

    private IQueryable<Product> BuildFilteredQuery(string? keyword, decimal? minPrice, decimal? maxPrice, int? minStock, int? maxStock)
    {
        IQueryable<Product> query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string search = keyword.Trim();
            query = query.Where(x => x.Name.Contains(search) || (x.Description != null && x.Description.Contains(search)));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(x => x.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= maxPrice.Value);
        }

        if (minStock.HasValue)
        {
            query = query.Where(x => x.Stock >= minStock.Value);
        }

        if (maxStock.HasValue)
        {
            query = query.Where(x => x.Stock <= maxStock.Value);
        }

        return query;
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sortBy, string? sortOrder)
    {
        bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        return sortBy?.ToLowerInvariant() switch
        {
            "name" => desc ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name),
            "price" => desc ? query.OrderByDescending(x => x.Price) : query.OrderBy(x => x.Price),
            "stock" => desc ? query.OrderByDescending(x => x.Stock) : query.OrderBy(x => x.Stock),
            _ => desc ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
        };
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentException("Product name is required.");
        }

        if (product.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }

        if (product.Stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }
    }
}
