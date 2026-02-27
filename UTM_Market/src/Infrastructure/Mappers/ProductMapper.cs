using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Static mapper for Product transformations.
/// Uses C# 14 static extension methods to minimize overhead and ensure AOT compatibility.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforms an infrastructure ProductoEntity into a Domain Product.
    /// </summary>
    /// <param name="entity">Source persistence model.</param>
    /// <returns>A validated domain entity.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforms a Domain Product into an infrastructure ProductoEntity.
    /// </summary>
    /// <param name="product">Source domain entity.</param>
    /// <returns>A persistence-ready model.</returns>
    public static ProductoEntity ToEntity(this Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductoEntity(product.ProductID, product.SKU)
        {
            Nombre = product.Name,
            Marca = product.Brand,
            Precio = product.Price,
            Stock = product.Stock
        };
    }
}
