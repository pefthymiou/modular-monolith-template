using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.PostgreSql;

namespace ModularMonolith.Api.IntegrationTests;

/// <summary>
/// Boots the real Api host against a throwaway Postgres container instead of mocks, so tests exercise
/// the actual EF Core mappings and the in-memory event bus across module boundaries.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Database"] = _postgres.GetConnectionString(),
            });
        });
    }

    public ValueTask InitializeAsync() => new(_postgres.StartAsync());

    public new async ValueTask DisposeAsync()
    {
        await _postgres.DisposeAsync();
        Dispose();
    }
}
