namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure entity mapping directly to the 'Venta' table.
/// Optimized for Native AOT with manual mapping support.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public byte Estatus
    {
        get => field;
        set => field = (value < 1 || value > 3) ? throw new ArgumentException("Estatus inválido (1: Pendiente, 2: Completada, 3: Cancelada).") : value;
    }

    public int TotalArticulos
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalArticulos no puede ser negativo.") : value;
    }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("TotalVenta no puede ser negativo.") : value;
    }
}
