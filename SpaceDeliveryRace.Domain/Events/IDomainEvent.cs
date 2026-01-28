namespace SpaceDeliveryRace.Domain.Events
{
    public interface IDomainEvent
    {
        long SequenceNumber { get; }
        DateTime Timestamp { get; }
        Guid DeliveryId { get; }
    }
}