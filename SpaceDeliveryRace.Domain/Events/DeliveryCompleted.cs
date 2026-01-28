namespace SpaceDeliveryRace.Domain.Events
{
    public class DeliveryCompleted : IDomainEvent
    {
        public long SequenceNumber { get; }
        public DateTime Timestamp { get; }
        public Guid DeliveryId { get; }
        public TimeSpan Duration { get; }

        public DeliveryCompleted(long sequenceNumber, DateTime timestamp, Guid deliveryId, TimeSpan duration)
        {
            SequenceNumber = sequenceNumber;
            Timestamp = timestamp;
            DeliveryId = deliveryId;
            Duration = duration;
        }
    }
}