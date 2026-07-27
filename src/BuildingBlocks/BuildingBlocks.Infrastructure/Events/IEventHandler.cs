namespace BuildingBlocks.Infrastructure.Events;

public interface IEventHandler<in TEvent>
    where TEvent : class
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken = default);
}
