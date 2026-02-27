namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure entity mapping directly to the 'Producto' table.
/// Optimized for Native AOT with manual mapping support.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    public int ProductoID { get; init; } = productoId;
    public string SKU { get; init; } = sku;
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El Precio no puede ser negativo.") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El Stock no puede ser negativo.") : value;
    }
}
