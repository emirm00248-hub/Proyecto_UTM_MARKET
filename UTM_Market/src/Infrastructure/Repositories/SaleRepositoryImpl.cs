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
/// AOT-safe implementation of ISaleRepository.
/// Uses manual SqlDataReader mapping and JOINs to prevent N+1 issues.
/// </summary>
public class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            SELECT 
                v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                d.DetalleID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle,
                p.ProductoID, p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM Venta v
            LEFT JOIN Detalle_Venta d ON v.VentaID = d.VentaID
            LEFT JOIN Producto p ON d.ProductoID = p.ProductoID
            ORDER BY v.VentaID";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        Sale? currentSale = null;

        while (await reader.ReadAsync(ct))
        {
            int saleId = reader.GetInt32(0);

            if (currentSale == null || currentSale.SaleID != saleId)
            {
                if (currentSale != null) yield return currentSale;

                currentSale = MapVenta(reader).ToDomain();
            }

            if (!reader.IsDBNull(6)) // If DetalleID is not null
            {
                var detailEntity = MapDetalle(reader);
                var productEntity = MapProducto(reader);
                currentSale.Details.Add(detailEntity.ToDomain(productEntity.ToDomain()));
            }
        }

        if (currentSale != null) yield return currentSale;
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        const string sql = @"
            SELECT 
                v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                d.DetalleID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle,
                p.ProductoID, p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM Venta v
            LEFT JOIN Detalle_Venta d ON v.VentaID = d.VentaID
            LEFT JOIN Producto p ON d.ProductoID = p.ProductoID
            WHERE v.VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        Sale? sale = null;

        while (await reader.ReadAsync(ct))
        {
            if (sale == null)
            {
                sale = MapVenta(reader).ToDomain();
            }

            if (!reader.IsDBNull(6))
            {
                var detailEntity = MapDetalle(reader);
                var productEntity = MapProducto(reader);
                sale.Details.Add(detailEntity.ToDomain(productEntity.ToDomain()));
            }
        }

        return sale;
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        
        var sql = new System.Text.StringBuilder(@"
            SELECT 
                v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                d.DetalleID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle,
                p.ProductoID, p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM Venta v
            LEFT JOIN Detalle_Venta d ON v.VentaID = d.VentaID
            LEFT JOIN Producto p ON d.ProductoID = p.ProductoID
            WHERE 1=1");

        using var command = new SqlCommand();

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sql.Append(" AND v.Folio = @folio");
            command.Parameters.AddWithValue("@folio", filter.Folio);
        }
        if (filter.Status.HasValue)
        {
            sql.Append(" AND v.Estatus = @status");
            // Map domain status back to byte for DB
            byte statusVal = filter.Status.Value switch {
                SaleStatus.Pending => 1,
                SaleStatus.Completed => 2,
                SaleStatus.Cancelled => 3,
                _ => 1
            };
            command.Parameters.AddWithValue("@status", statusVal);
        }
        if (filter.StartDate.HasValue)
        {
            sql.Append(" AND v.FechaVenta >= @start");
            command.Parameters.AddWithValue("@start", filter.StartDate.Value);
        }
        if (filter.EndDate.HasValue)
        {
            sql.Append(" AND v.FechaVenta <= @end");
            command.Parameters.AddWithValue("@end", filter.EndDate.Value);
        }

        sql.Append(" ORDER BY v.VentaID");
        command.CommandText = sql.ToString();
        command.Connection = connection;

        using var reader = await command.ExecuteReaderAsync(ct);
        Sale? currentSale = null;

        while (await reader.ReadAsync(ct))
        {
            int saleId = reader.GetInt32(0);

            if (currentSale == null || currentSale.SaleID != saleId)
            {
                if (currentSale != null) yield return currentSale;
                currentSale = MapVenta(reader).ToDomain();
            }

            if (!reader.IsDBNull(6))
            {
                var detailEntity = MapDetalle(reader);
                var productEntity = MapProducto(reader);
                currentSale.Details.Add(detailEntity.ToDomain(productEntity.ToDomain()));
            }
        }

        if (currentSale != null) yield return currentSale;
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @totalItems, @totalVenta, @estatus);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var ventaEntity = sale.ToEntity();
            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@folio", ventaEntity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", ventaEntity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalItems", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);

            var saleId = (int?)await cmdVenta.ExecuteScalarAsync(ct) ?? throw new InvalidOperationException("Failed to insert sale.");

            const string sqlDetail = @"
                INSERT INTO Detalle_Venta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @productoId, @precio, @cantidad, @total);";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(saleId);
                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@ventaId", saleId);
                cmdDetail.Parameters.AddWithValue("@productoId", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cantidad", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(ct);
            }

            await transaction.CommitAsync(ct);
            
            // Return hydrated domain object (or just the ID if preferred, but contract says Sale)
            return (await GetByIdAsync(saleId, ct))!;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(ct);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlUpdateVenta = @"
                UPDATE Venta 
                SET Folio = @folio, FechaVenta = @fecha, TotalArticulos = @totalItems, TotalVenta = @totalVenta, Estatus = @estatus
                WHERE VentaID = @id";

            var ventaEntity = sale.ToEntity();
            using var cmdVenta = new SqlCommand(sqlUpdateVenta, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@id", ventaEntity.VentaID);
            cmdVenta.Parameters.AddWithValue("@folio", ventaEntity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", ventaEntity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalItems", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);
            await cmdVenta.ExecuteNonQueryAsync(ct);

            // Simple strategy for details: Delete and re-insert (or implement diffing if needed)
            const string sqlDeleteDetails = "DELETE FROM Detalle_Venta WHERE VentaID = @ventaId";
            using var cmdDel = new SqlCommand(sqlDeleteDetails, connection, transaction);
            cmdDel.Parameters.AddWithValue("@ventaId", sale.SaleID);
            await cmdDel.ExecuteNonQueryAsync(ct);

            const string sqlDetail = @"
                INSERT INTO Detalle_Venta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @productoId, @precio, @cantidad, @total);";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(sale.SaleID);
                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@ventaId", sale.SaleID);
                cmdDetail.Parameters.AddWithValue("@productoId", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cantidad", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(ct);
            }

            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    private static VentaEntity MapVenta(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetString(1))
    {
        FechaVenta = reader.GetDateTime(2),
        TotalArticulos = reader.GetInt32(3),
        TotalVenta = reader.GetDecimal(4),
        Estatus = reader.GetByte(5)
    };

    private static DetalleVentaEntity MapDetalle(SqlDataReader reader) => new(reader.GetInt32(6), reader.GetInt32(0), reader.GetInt32(10))
    {
        PrecioUnitario = reader.GetDecimal(7),
        Cantidad = reader.GetInt32(8),
        TotalDetalle = reader.GetDecimal(9)
    };

    private static ProductoEntity MapProducto(SqlDataReader reader) => new(reader.GetInt32(10), reader.GetString(12))
    {
        Nombre = reader.GetString(11),
        Marca = reader.IsDBNull(13) ? null : reader.GetString(13),
        Precio = reader.GetDecimal(14),
        Stock = reader.GetInt32(15)
    };
}
