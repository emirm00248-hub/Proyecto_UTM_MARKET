using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Criteria for filtering products in search operations.
/// Designed for Native AOT compatibility by avoiding dynamic Expressions.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null);

/// <summary>
/// Defines the persistence contract for the Product aggregate.
/// Optimized for .NET 10 and Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Streams all products from the database.
    /// Uses IAsyncEnumerable for memory-efficient data processing.
    /// </summary>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves a product by its unique database identifier.
    /// </summary>
    /// <returns>The product if found; otherwise, null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Searches for products based on specific criteria.
    /// </summary>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Persists a new product to the data store.
    /// </summary>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing product's information.
    /// </summary>
    Task<bool> UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Performs an atomic update of a product's stock levels.
    /// </summary>
    Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default);

    /// <summary>
    /// Removes a product from the system.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
