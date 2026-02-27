namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Update the inventory stock level of a specific product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    Task<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default);
}
