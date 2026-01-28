namespace SpaceDeliveryRace.Domain.Models
{
    public class Driver
    {
        public Guid Id { get; }
        public string Name { get; }

        public Driver(Guid id, string name)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}