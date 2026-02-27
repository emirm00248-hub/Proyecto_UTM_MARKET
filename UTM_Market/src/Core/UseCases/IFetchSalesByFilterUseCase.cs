using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Filter sales based on domain criteria (Folio, Date range, Status).
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
