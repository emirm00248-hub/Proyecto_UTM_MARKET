using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Retrieve all products from the catalog.
/// </summary>
public interface IGetAllProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
