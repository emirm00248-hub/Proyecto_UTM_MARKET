using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Use Case: Update the information of an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    Task<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
