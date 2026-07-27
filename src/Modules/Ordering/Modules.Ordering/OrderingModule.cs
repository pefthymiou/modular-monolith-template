using BuildingBlocks.Infrastructure.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Ordering.Features.GetOrderById;
using Modules.Ordering.Features.PlaceOrder;
using Modules.Ordering.Infrastructure;

namespace Modules.Ordering;

public sealed class OrderingModule : IModule
{
    public string Name => "Ordering";

    public void AddModule(IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' was not configured.");

        services.AddDbContext<OrderingDbContext>(options => options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", OrderingDbContext.Schema)));
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        PlaceOrderEndpoint.Map(endpoints);
        GetOrderByIdEndpoint.Map(endpoints);
    }

    public async Task ApplyMigrationsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        await using OrderingDbContext dbContext = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
