using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;
using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Enums;
using System.Collections.Concurrent;

namespace SpaceDeliveryRace.Infrastructure.Persistence
{
    public class InMemoryDeliveryRepository : IDeliveryRepository
    {
        private readonly ConcurrentDictionary<Guid, DeliverySnapshot> _snapshots = new();
        private readonly ConcurrentDictionary<Guid, List<IDomainEvent>> _eventStore = new();
        private readonly ConcurrentDictionary<Guid, object> _locks = new();

public Task<Delivery?> GetByIdAsync(Guid id)
        {
            var deliveryLock = _locks.GetOrAdd(id, _ => new object());
            lock(deliveryLock)
            {
                if (_snapshots.TryGetValue(id, out var snapshot))
                {
                    var delivery = new Delivery(snapshot.Id, snapshot.DriverId, snapshot.VehicleId, snapshot.RouteId);
                    delivery.Version = snapshot.Version;
                    
                    // Replay events to build current business state
                    if (_eventStore.TryGetValue(id, out var events))
                    {
                        foreach (var evt in events)
                        {
                            delivery.Apply(evt); // Apply without version mutation
                        }
                    }
                    
                    // Set final version from stream length
                    delivery.Version = events.Count;
                    
                    return Task.FromResult<Delivery?>(delivery);
                }
                
                // Create empty event stream for new deliveries
                _eventStore.TryAdd(id, new List<IDomainEvent>());
                return Task.FromResult<Delivery?>(null);
            }
        }

        public Task<IReadOnlyList<IDomainEvent>> GetEventsAsync(Guid id)
        {
            var deliveryLock = _locks.GetOrAdd(id, _ => new object());
            lock(deliveryLock)
            {
                if (_eventStore.TryGetValue(id, out var events))
                {
                    return Task.FromResult<IReadOnlyList<IDomainEvent>>(events.ToList().AsReadOnly());
                }
                
                // Initialize empty stream if not exists
                _eventStore.TryAdd(id, new List<IDomainEvent>());
                return Task.FromResult<IReadOnlyList<IDomainEvent>>(new List<IDomainEvent>().AsReadOnly());
            }
        }

        public Task SaveAsync(Delivery delivery, long expectedVersion)
        {
            if (delivery == null)
                throw new ArgumentNullException(nameof(delivery));

            var deliveryLock = _locks.GetOrAdd(delivery.Id, _ => new object());
            
            lock (deliveryLock)
            {
                // Get current version from event stream length
                var currentVersion = _eventStore.TryGetValue(delivery.Id, out var events) ? events.Count : 0;
                
                // Validate expected version
                if (_snapshots.ContainsKey(delivery.Id))
                {
                    // Existing delivery - validate version
                    if (expectedVersion == -1)
                        throw new InvalidOperationException($"Delivery {delivery.Id} already exists");
                    if (currentVersion != expectedVersion)
                        throw new ConcurrencyException(
                            $"Version conflict for delivery {delivery.Id}. Expected {expectedVersion}, but actual is {currentVersion}",
                            expectedVersion,
                            currentVersion);
                }
                else
                {
                    // New delivery - should not exist
                    if (expectedVersion != -1 && expectedVersion != 0)
                        throw new ConcurrencyException(
                            $"Expected version {expectedVersion} for new delivery {delivery.Id}, but should be -1 or 0",
                            expectedVersion,
                            0);
                }

                // Initialize event store if needed
                if (!_eventStore.ContainsKey(delivery.Id))
                {
                    _eventStore[delivery.Id] = new List<IDomainEvent>();
                }

                // Append events with proper sequence numbers
                var eventStream = _eventStore[delivery.Id];
                var uncommittedEvents = delivery.UncommittedEvents.ToList();
                
                for (int i = 0; i < uncommittedEvents.Count; i++)
                {
                    var domainEvent = uncommittedEvents[i];
                    var sequenceNumber = currentVersion + i + 1;
                    
                    // Update sequence number based on event type
                    switch (domainEvent)
                    {
                        case DeliveryStarted started:
                            eventStream.Add(new DeliveryStarted(sequenceNumber, started.Timestamp, started.DeliveryId, started.DriverId, started.VehicleId));
                            break;
                        case CheckpointReached checkpoint:
                            eventStream.Add(new CheckpointReached(sequenceNumber, checkpoint.Timestamp, checkpoint.DeliveryId, checkpoint.Checkpoint));
                            break;
                        case IncidentOccurred incident:
                            eventStream.Add(new IncidentOccurred(sequenceNumber, incident.Timestamp, incident.DeliveryId, incident.Type, incident.Severity, incident.Notes, incident.Delay));
                            break;
                        case DeliveryCompleted completed:
                            eventStream.Add(new DeliveryCompleted(sequenceNumber, completed.Timestamp, completed.DeliveryId, completed.Duration));
                            break;
                        default:
                            eventStream.Add(domainEvent);
                            break;
                    }
                }

                // Compute new version from stream length
                var newVersion = eventStream.Count;
                
                // Update aggregate instance version for caller
                delivery.Version = newVersion;
                
                // Create and store snapshot with correct version
                var snapshot = delivery.ToSnapshot(); // Uses updated version
                _snapshots[delivery.Id] = snapshot;

                // Clear events ONLY after successful atomic operation
                delivery.MarkAllEventsCommitted();
            }

            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Delivery>> GetAllAsync()
        {
            var deliveries = new List<Delivery>();
            
            foreach (var kvp in _snapshots)
            {
                var delivery = RebuildDeliveryFromSnapshot(kvp.Value);
                if (delivery != null)
                {
                    deliveries.Add(delivery);
                }
            }
            
            return Task.FromResult<IReadOnlyList<Delivery>>(deliveries.AsReadOnly());
        }

        public Task<IReadOnlyList<Delivery>> GetByStatusAsync(DeliveryStatus status)
        {
            var deliveries = new List<Delivery>();
            
            foreach (var kvp in _snapshots)
            {
                var delivery = RebuildDeliveryFromSnapshot(kvp.Value);
                if (delivery != null && delivery.Status == status)
                {
                    deliveries.Add(delivery);
                }
            }
            
            return Task.FromResult<IReadOnlyList<Delivery>>(deliveries.AsReadOnly());
        }

        public Task<IReadOnlyList<Delivery>> GetByDriverAsync(Guid driverId)
        {
            var deliveries = new List<Delivery>();
            
            foreach (var kvp in _snapshots)
            {
                var delivery = RebuildDeliveryFromSnapshot(kvp.Value);
                if (delivery != null && delivery.DriverId == driverId)
                {
                    deliveries.Add(delivery);
                }
            }
            
            return Task.FromResult<IReadOnlyList<Delivery>>(deliveries.AsReadOnly());
        }

        private Delivery? RebuildDeliveryFromSnapshot(DeliverySnapshot snapshot)
        {
            var delivery = new Delivery(snapshot.Id, snapshot.DriverId, snapshot.VehicleId, snapshot.RouteId);
            
            // Replay events to build current state
            if (_eventStore.TryGetValue(snapshot.Id, out var events))
            {
                foreach (var evt in events)
                {
                    delivery.Apply(evt); // Apply without version mutation
                }
            }
            
            // Set final version from stream length
            delivery.Version = events?.Count ?? 0;
            
            return delivery;
        }
    }
}