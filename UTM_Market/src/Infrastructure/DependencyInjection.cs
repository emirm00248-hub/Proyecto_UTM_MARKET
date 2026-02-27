using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Repositories;

namespace UTM_Market.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection registration.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers data infrastructure services.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        
        return services;
    }
}
