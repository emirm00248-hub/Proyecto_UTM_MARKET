namespace UTM_Market.Core.Entities;

/// <summary>
/// Domain aggregate root representing a sale.
/// Orchestrates sale details and provides aggregate business logic.
/// </summary>
public class Sale(int saleId, string folio)
{
    public int SaleID { get; init; } = saleId;
    public string Folio { get; init; } = folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    public List<SaleDetail> Details { get; } = [];

    /// <summary>
    /// Total quantity of items in the sale.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Total monetary value of the sale.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    public void AddDetail(Product product, int quantity)
    {
        Details.Add(new SaleDetail(product, quantity));
    }
}
