using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Application.Interfaces;

namespace SpaceDeliveryRace.Infrastructure.Events
{
    public class InProcessEventDispatcher : IEventDispatcher
    {
        private readonly Dictionary<Type, List<object>> _handlers = new();

        public void Register<TEvent>(IEventHandler<TEvent> handler)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            var eventType = typeof(TEvent);
            if (!_handlers.ContainsKey(eventType))
            {
                _handlers[eventType] = new List<object>();
            }
            _handlers[eventType].Add(handler);
        }

        public async Task DispatchAsync(params IDomainEvent[] events)
        {
            if (events == null || events.Length == 0)
                return;

            // Dispatch each event to its registered handlers
            foreach (var domainEvent in events)
            {
                var eventType = domainEvent.GetType();
                if (_handlers.TryGetValue(eventType, out var handlers))
                {
                    foreach (var handler in handlers)
                    {
                        // Use reflection to call HandleAsync method
                        var handleMethod = handler.GetType().GetMethod("HandleAsync", new[] { eventType });
                        if (handleMethod != null)
                        {
                            await (Task)handleMethod.Invoke(handler, new[] { domainEvent });
                        }
                    }
                }
                
                // Also log the event for debugging
                System.Console.WriteLine($"Event dispatched: {domainEvent.GetType().Name} - DeliveryId: {domainEvent.DeliveryId}");
            }
        }
    }
}