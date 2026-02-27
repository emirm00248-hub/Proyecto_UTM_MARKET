using System.Data;

namespace UTM_Market.Infrastructure.Data;

/// <summary>
/// Contract for creating database connections.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates and returns a new database connection.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);
}
