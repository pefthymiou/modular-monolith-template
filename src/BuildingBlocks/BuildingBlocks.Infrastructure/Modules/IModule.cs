using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Modules;

public interface IModule
{
    string Name { get; }

    void AddModule(IServiceCollection services, IConfiguration configuration);

    void MapEndpoints(IEndpointRouteBuilder endpoints);

    Task ApplyMigrationsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default);
}
