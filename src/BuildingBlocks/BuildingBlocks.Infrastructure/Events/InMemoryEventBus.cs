using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Events;

/// <summary>
/// Minimal in-process pub/sub used for cross-module integration events instead of a mediator library.
/// Each publish resolves handlers in a fresh DI scope so scoped dependencies (e.g. a module's DbContext) work correctly.
/// </summary>
public sealed class InMemoryEventBus(IServiceScopeFactory scopeFactory) : IEventBus
{
    public async Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        IEnumerable<IEventHandler<TEvent>> handlers = scope.ServiceProvider.GetServices<IEventHandler<TEvent>>();

        foreach (IEventHandler<TEvent> handler in handlers)
        {
            await handler.HandleAsync(integrationEvent, cancellationToken);
        }
    }
}
