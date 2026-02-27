using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Retrieve all sales records from the system.
/// Optimized for streaming to reduce memory footprint.
/// </summary>
public interface IFetchAllSalesUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
