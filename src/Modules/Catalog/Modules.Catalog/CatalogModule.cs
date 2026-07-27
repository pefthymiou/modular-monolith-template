using BuildingBlocks.Infrastructure.Events;
using BuildingBlocks.Infrastructure.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Catalog.Contracts;
using Modules.Catalog.Features.CreateProduct;
using Modules.Catalog.Features.DecrementStockOnOrderPlaced;
using Modules.Catalog.Features.GetProductById;
using Modules.Catalog.Infrastructure;
using Modules.Ordering.Contracts;

namespace Modules.Catalog;

public sealed class CatalogModule : IModule
{
    public string Name => "Catalog";

    public void AddModule(IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' was not configured.");

        services.AddDbContext<CatalogDbContext>(options => options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.Schema)));

        services.AddScoped<ICatalogProductLookup, CatalogProductLookup>();
        services.AddScoped<IEventHandler<OrderPlaced>, DecrementStockOnOrderPlacedHandler>();
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        CreateProductEndpoint.Map(endpoints);
        GetProductByIdEndpoint.Map(endpoints);
    }

    public async Task ApplyMigrationsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        await using CatalogDbContext dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
