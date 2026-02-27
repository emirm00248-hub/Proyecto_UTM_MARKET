using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Static mapper for Sale and SaleDetail transformations.
/// Orchestrates deep mapping between persistence entities and domain objects.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Maps a VentaEntity to a Domain Sale.
    /// Note: Details must be mapped separately and added to the Sale object.
    /// </summary>
    public static Sale ToDomain(this VentaEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = MapStatusToDomain(entity.Estatus)
        };

        return sale;
    }

    /// <summary>
    /// Maps a Sale domain object to a VentaEntity.
    /// </summary>
    public static VentaEntity ToEntity(this Sale sale)
    {
        ArgumentNullException.ThrowIfNull(sale);

        return new VentaEntity(sale.SaleID, sale.Folio)
        {
            FechaVenta = sale.SaleDate,
            Estatus = MapStatusToPersistence(sale.Status),
            TotalArticulos = sale.TotalItems,
            TotalVenta = sale.TotalSale
        };
    }

    /// <summary>
    /// Maps a DetalleVentaEntity to a Domain SaleDetail.
    /// Requires the associated Product to maintain domain integrity.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        // Ensure we are mapping the correct product
        if (entity.ProductoID != product.ProductID)
            throw new ArgumentException("Product ID mismatch during mapping.");

        return new SaleDetail(product, entity.Cantidad);
    }

    /// <summary>
    /// Maps a SaleDetail domain object to a DetalleVentaEntity.
    /// </summary>
    public static DetalleVentaEntity ToEntity(this SaleDetail detail, int ventaId, int detalleId = 0)
    {
        ArgumentNullException.ThrowIfNull(detail);

        return new DetalleVentaEntity(detalleId, ventaId, detail.Product.ProductID)
        {
            PrecioUnitario = detail.UnitPrice,
            Cantidad = detail.Quantity,
            TotalDetalle = detail.TotalDetail
        };
    }

    private static SaleStatus MapStatusToDomain(byte status) => status switch
    {
        1 => SaleStatus.Pending,
        2 => SaleStatus.Completed,
        3 => SaleStatus.Cancelled,
        _ => SaleStatus.Pending // Default fallback
    };

    private static byte MapStatusToPersistence(SaleStatus status) => status switch
    {
        SaleStatus.Pending => 1,
        SaleStatus.Completed => 2,
        SaleStatus.Cancelled => 3,
        SaleStatus.Refunded => 3, // Mapping Refunded to Cancelled if not supported in DB
        _ => 1
    };
}
