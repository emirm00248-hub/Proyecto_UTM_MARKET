namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure entity mapping directly to the 'Detalle_Venta' table.
/// Optimized for Native AOT with manual mapping support.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleID { get; init; } = detalleId;
    public int VentaID { get; init; } = ventaId;
    public int ProductoID { get; init; } = productoId;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("PrecioUnitario no puede ser negativo.") : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("Cantidad no puede ser negativa.") : value;
    }

    public decimal TotalDetalle
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalDetalle no puede ser negativo.") : value;
    }
}
