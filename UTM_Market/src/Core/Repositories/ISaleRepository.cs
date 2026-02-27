using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Criteria for filtering sales in search operations.
/// Optimized for Native AOT and compliant with C# 14 syntax.
/// </summary>
public record SaleFilter(
    string? Folio = null,
    SaleStatus? Status = null)
{
    /// <summary>
    /// Optional start date for filtering.
    /// </summary>
    public DateTime? StartDate { get; init; }

    /// <summary>
    /// Optional end date for filtering. 
    /// Uses 'field' keyword to ensure EndDate is not before StartDate.
    /// </summary>
    public DateTime? EndDate
    {
        get => field;
        init => field = (value < StartDate) 
            ? throw new ArgumentException("EndDate cannot be earlier than StartDate") 
            : value;
    }

    /// <summary>
    /// Minimum total value for filtering.
    /// </summary>
    public decimal? MinTotal
    {
        get => field;
        init => field = value < 0 ? throw new ArgumentException("MinTotal cannot be negative") : value;
    }

    /// <summary>
    /// Maximum total value for filtering.
    /// </summary>
    public decimal? MaxTotal
    {
        get => field;
        init => field = (value < MinTotal) 
            ? throw new ArgumentException("MaxTotal cannot be less than MinTotal") 
            : value;
    }
}

/// <summary>
/// Defines the persistence contract for the Sale aggregate root.
/// Optimized for .NET 10 streaming and Native AOT performance.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Streams all sales from the database without loading the entire collection into memory.
    /// </summary>
    /// <param name="ct">Cooperative cancellation token.</param>
    /// <returns>An asynchronous stream of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves a complete sale including its details by identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="ct">Cooperative cancellation token.</param>
    /// <returns>A fully hydrated Sale object or null if not found.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Finds sales matching the provided filtering criteria.
    /// </summary>
    /// <param name="filter">Search criteria.</param>
    /// <param name="ct">Cooperative cancellation token.</param>
    /// <returns>A stream of matching Sale objects.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Persists a new sale and its associated details.
    /// </summary>
    /// <param name="sale">The domain sale object to add.</param>
    /// <param name="ct">Cooperative cancellation token.</param>
    /// <returns>The persisted sale with its database-generated ID.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing sale and synchronizes its details collection.
    /// </summary>
    /// <param name="sale">The sale object with updated state.</param>
    /// <param name="ct">Cooperative cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(Sale sale, CancellationToken ct = default);
}
