using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Domain.Events
{
    public class CheckpointReached : IDomainEvent
    {
        public long SequenceNumber { get; }
        public DateTime Timestamp { get; }
        public Guid DeliveryId { get; }
        public Checkpoint Checkpoint { get; }

        public CheckpointReached(long sequenceNumber, DateTime timestamp, Guid deliveryId, Checkpoint checkpoint)
        {
            SequenceNumber = sequenceNumber;
            Timestamp = timestamp;
            DeliveryId = deliveryId;
            Checkpoint = checkpoint;
        }
    }
}