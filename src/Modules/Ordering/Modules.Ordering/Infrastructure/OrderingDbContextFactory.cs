using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Modules.Ordering.Infrastructure;

/// <summary>
/// Lets `dotnet ef migrations add` run against this module's project directly,
/// without needing to load the whole Api host. Not used at runtime.
/// </summary>
public sealed class OrderingDbContextFactory : IDesignTimeDbContextFactory<OrderingDbContext>
{
    public OrderingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OrderingDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Database=modularmonolith;Username=postgres;Password=postgres",
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", OrderingDbContext.Schema));

        return new OrderingDbContext(optionsBuilder.Options);
    }
}
