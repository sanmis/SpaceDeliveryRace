using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Domain.ValueObjects
{
    public record Checkpoint
    {
        public Location Location { get; }
        public int SequenceNumber { get; }

        public Checkpoint(Location location, int sequenceNumber)
        {
            if (location == null)
                throw new ArgumentException("Location cannot be null", nameof(location));

            if (sequenceNumber <= 0)
                throw new ArgumentException("Sequence number must be positive", nameof(sequenceNumber));

            Location = location;
            SequenceNumber = sequenceNumber;
        }

        public override string ToString()
        {
            return $"{SequenceNumber}: {Location}";
        }
    }
}