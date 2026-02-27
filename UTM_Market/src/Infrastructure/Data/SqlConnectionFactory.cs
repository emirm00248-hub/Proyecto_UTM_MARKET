using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace UTM_Market.Infrastructure.Data;

/// <summary>
/// SQL Server implementation of the connection factory.
/// Uses C# 14 'field' keyword for connection string validation.
/// </summary>
public class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private string ConnectionString 
    { 
        get => field;
        init => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Connection string cannot be empty.") 
            : value;
    } = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("DefaultConnection not found in configuration.");

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
