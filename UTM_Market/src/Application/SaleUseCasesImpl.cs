using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

public class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);
}

public class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default) 
        => repository.GetByIdAsync(id, ct);
}

public class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default) 
        => repository.FindAsync(filter, ct);
}

public class CreateSaleUseCaseImpl(ISaleRepository repository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default) 
    {
        ArgumentNullException.ThrowIfNull(sale);
        if (sale.Details.Count == 0) throw new InvalidOperationException("Cannot create a sale without details.");
        
        return await repository.AddAsync(sale, ct);
    }
}

public class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken ct = default) 
    {
        var sale = await repository.GetByIdAsync(id, ct);
        if (sale == null) return false;

        // Domain logic: Cannot cancel a completed sale in this business rule
        if (sale.Status == SaleStatus.Completed && newStatus == SaleStatus.Cancelled)
            throw new InvalidOperationException("Cannot cancel a completed sale.");

        sale.Status = newStatus;
        await repository.UpdateAsync(sale, ct);
        return true;
    }
}
