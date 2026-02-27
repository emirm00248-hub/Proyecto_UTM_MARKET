using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Update only the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken ct = default);
}
