using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// AOT-safe implementation of IProductRepository.
/// Uses manual SqlDataReader mapping to avoid reflection.
/// </summary>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";
        
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id";
        
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        
        var sql = new System.Text.StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1");
        using var command = new SqlCommand();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Nombre LIKE @name");
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }
        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql.Append(" AND SKU = @sku");
            command.Parameters.AddWithValue("@sku", filter.SKU);
        }
        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sql.Append(" AND Marca LIKE @brand");
            command.Parameters.AddWithValue("@brand", $"%{filter.Brand}%");
        }
        if (filter.MinPrice.HasValue)
        {
            sql.Append(" AND Precio >= @minPrice");
            command.Parameters.AddWithValue("@minPrice", filter.MinPrice.Value);
        }
        if (filter.MaxPrice.HasValue)
        {
            sql.Append(" AND Precio <= @maxPrice");
            command.Parameters.AddWithValue("@maxPrice", filter.MaxPrice.Value);
        }

        command.CommandText = sql.ToString();
        command.Connection = connection;

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", entity.Marca ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(ct);
        return result as int? ?? 0;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            UPDATE Producto 
            SET Nombre = @nombre, Marca = @marca, Precio = @precio, Stock = @stock
            WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", entity.Marca ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newStock);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = "DELETE FROM Producto WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    /// <summary>
    /// Manual mapping from SqlDataReader to ProductoEntity.
    /// This is the heart of Native AOT compatibility.
    /// </summary>
    private static ProductoEntity MapToEntity(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(0), // ProductoID
            reader.GetString(2) // SKU
        )
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
