using SpaceDeliveryRace.Domain.Enums;

namespace SpaceDeliveryRace.Domain.Events
{
    public class IncidentOccurred : IDomainEvent
    {
        public long SequenceNumber { get; }
        public DateTime Timestamp { get; }
        public Guid DeliveryId { get; }
        public IncidentType Type { get; }
        public Severity Severity { get; }
        public string Notes { get; }
        public TimeSpan? Delay { get; }

        public IncidentOccurred(long sequenceNumber, DateTime timestamp, Guid deliveryId, IncidentType type, Severity severity, string notes, TimeSpan? delay = null)
        {
            SequenceNumber = sequenceNumber;
            Timestamp = timestamp;
            DeliveryId = deliveryId;
            Type = type;
            Severity = severity;
            Notes = notes;
            Delay = delay;
        }
    }
}