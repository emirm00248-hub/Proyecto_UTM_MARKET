namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents a specific line item within a sale.
/// Preserves historical price and provides calculated totals.
/// </summary>
public class SaleDetail
{
    public Product Product { get; init; }
    public decimal UnitPrice { get; init; }
    public int Quantity { get; set; }

    public SaleDetail(Product product, int quantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        // Capture historical price from product at creation time
        UnitPrice = product.Price;
        Quantity = quantity > 0 ? quantity : throw new ArgumentException("Quantity must be greater than zero");
    }

    /// <summary>
    /// Calculated total for this detail line.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
