using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

public class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);
}

public class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int id, CancellationToken ct = default) 
        => repository.GetByIdAsync(id, ct);
}

public class SearchProductsUseCaseImpl(IProductRepository repository) : ISearchProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default) 
        => repository.FindAsync(filter, ct);
}

public class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public Task<int> ExecuteAsync(Product product, CancellationToken ct = default) 
    {
        ArgumentNullException.ThrowIfNull(product);
        return repository.AddAsync(product, ct);
    }
}

public class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public Task<bool> ExecuteAsync(Product product, CancellationToken ct = default) 
    {
        ArgumentNullException.ThrowIfNull(product);
        return repository.UpdateAsync(product, ct);
    }
}

public class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public Task<bool> ExecuteAsync(int id, int newStock, CancellationToken ct = default) 
    {
        if (newStock < 0) throw new ArgumentException("Stock cannot be negative.");
        return repository.UpdateStockAsync(id, newStock, ct);
    }
}
