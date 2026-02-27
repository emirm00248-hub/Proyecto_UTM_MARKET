using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Retrieve a specific product by its identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    Task<Product?> ExecuteAsync(int id, CancellationToken ct = default);
}
