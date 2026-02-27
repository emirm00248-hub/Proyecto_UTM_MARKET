namespace UTM_Market.Core.Entities;

/// <summary>
/// Domain entity representing a product in the market.
/// Uses C# 14 'field' keyword for encapsulated validation logic.
/// </summary>
public class Product(int productId, string name, string sku)
{
    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; init; } = sku;
    public string? Brand { get; set; }

    public decimal Price
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("Price cannot be negative") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("Stock cannot be negative") : value;
    }
}
