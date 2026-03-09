namespace TodoApi.Models;

public class ProductStatistics
{
    public int TotalProducts { get; set; }

    public int TotalStock { get; set; }

    public decimal AveragePrice { get; set; }

    public decimal TotalInventoryValue { get; set; }
}
