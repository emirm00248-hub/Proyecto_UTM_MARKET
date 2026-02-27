using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Orchestrate the creation and persistence of a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
