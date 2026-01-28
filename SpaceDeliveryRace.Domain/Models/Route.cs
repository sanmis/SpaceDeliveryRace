namespace SpaceDeliveryRace.Domain.Models
{
    public class Route
    {
        public Guid Id { get; }
        public string Name { get; }
        public ValueObjects.Location Origin { get; }
        public ValueObjects.Location Destination { get; }
        public IReadOnlyList<ValueObjects.Checkpoint> Checkpoints { get; }

        public Route(Guid id, string name, ValueObjects.Location origin, ValueObjects.Location destination, IEnumerable<ValueObjects.Checkpoint> checkpoints)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Origin = origin ?? throw new ArgumentNullException(nameof(origin));
            Destination = destination ?? throw new ArgumentNullException(nameof(destination));
            Checkpoints = checkpoints?.ToList() ?? throw new ArgumentNullException(nameof(checkpoints));
        }
    }
}