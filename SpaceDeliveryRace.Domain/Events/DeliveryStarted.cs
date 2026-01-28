namespace SpaceDeliveryRace.Domain.Events
{
    public class DeliveryStarted : IDomainEvent
    {
        public long SequenceNumber { get; }
        public DateTime Timestamp { get; }
        public Guid DeliveryId { get; }
        public Guid DriverId { get; }
        public Guid VehicleId { get; }

        public DeliveryStarted(long sequenceNumber, DateTime timestamp, Guid deliveryId, Guid driverId, Guid vehicleId)
        {
            SequenceNumber = sequenceNumber;
            Timestamp = timestamp;
            DeliveryId = deliveryId;
            DriverId = driverId;
            VehicleId = vehicleId;
        }
    }
}