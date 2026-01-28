using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Domain.Entities
{
    public class Delivery
    {
        public Guid Id { get; }
        public Guid DriverId { get; private set; }
        public Guid VehicleId { get; private set; }
        public Guid RouteId { get; private set; }
        public DeliveryStatus Status { get; private set; }
        public long Version { get; internal set; }
        
        private readonly List<IDomainEvent> _events = new();
        public IReadOnlyCollection<IDomainEvent> UncommittedEvents => _events.AsReadOnly();

        private DateTime _startedAt;

        public Delivery(Guid id, Guid driverId, Guid vehicleId, Guid routeId)
        {
            Id = id;
            DriverId = driverId;
            VehicleId = vehicleId;
            RouteId = routeId;
            Status = DeliveryStatus.NotStarted;
            Version = 0;
        }

        public void StartDelivery()
        {
            if (Status != DeliveryStatus.NotStarted)
                throw new InvalidOperationException("Delivery can only be started when not started");

            Status = DeliveryStatus.InProgress;
            _startedAt = DateTime.UtcNow;
            
            _events.Add(new DeliveryStarted(0, DateTime.UtcNow, Id, DriverId, VehicleId));
        }

        public void ReachCheckpoint(Checkpoint checkpoint)
        {
            if (Status != DeliveryStatus.InProgress)
                throw new InvalidOperationException("Can only reach checkpoints when delivery is in progress");

            _events.Add(new CheckpointReached(0, DateTime.UtcNow, Id, checkpoint));
        }

        public void RecordIncident(IncidentType type, Severity severity, string notes, TimeSpan? delay = null)
        {
            if (Status != DeliveryStatus.InProgress)
                throw new InvalidOperationException("Can only record incidents when delivery is in progress");

            _events.Add(new IncidentOccurred(0, DateTime.UtcNow, Id, type, severity, notes, delay));
        }

        public void CompleteDelivery()
        {
            if (Status != DeliveryStatus.InProgress)
                throw new InvalidOperationException("Delivery can only be completed when in progress");

            Status = DeliveryStatus.Completed;
            var duration = DateTime.UtcNow - _startedAt;
            
            _events.Add(new DeliveryCompleted(0, DateTime.UtcNow, Id, duration));
        }

        public void MarkAllEventsCommitted()
        {
            _events.Clear();
        }

        /// <summary>
        /// Applies an event to update the delivery state (used for rehydration)
        /// </summary>
        public void Apply(IDomainEvent evt)
        {
            switch (evt)
            {
                case DeliveryStarted started:
                    Status = DeliveryStatus.InProgress;
                    _startedAt = started.Timestamp;
                    break;
                case CheckpointReached checkpoint:
                    // Checkpoint doesn't change state (would need checkpoint tracking)
                    break;
                case IncidentOccurred incident:
                    // Incident doesn't change state (would need incident tracking)
                    break;
                case DeliveryCompleted completed:
                    Status = DeliveryStatus.Completed;
                    break;
            }
        }

        public void ClearUncommittedEvents()
        {
            _events.Clear();
        }

        public DeliverySnapshot ToSnapshot()
        {
            return new DeliverySnapshot(Id, DriverId, VehicleId, RouteId, Status, Version, _startedAt);
        }
    }
}