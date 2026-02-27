using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Create and persist a new product.
/// </summary>
public interface ICreateProductUseCase
{
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
