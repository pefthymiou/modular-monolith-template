using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Events;

public static class EventBusServiceCollectionExtensions
{
    public static IServiceCollection AddInMemoryEventBus(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, InMemoryEventBus>();
        return services;
    }
}
