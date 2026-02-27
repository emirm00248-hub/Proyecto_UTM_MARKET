using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Retrieve a specific sale including its details by identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default);
}
