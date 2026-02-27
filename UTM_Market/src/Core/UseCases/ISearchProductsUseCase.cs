using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Search for products based on specific criteria.
/// </summary>
public interface ISearchProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
