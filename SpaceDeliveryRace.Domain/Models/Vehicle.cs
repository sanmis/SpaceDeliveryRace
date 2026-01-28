namespace SpaceDeliveryRace.Domain.Models
{
    public class Vehicle
    {
        public Guid Id { get; }
        public string Name { get; }
        public ValueObjects.VehicleType Type { get; }

        public Vehicle(Guid id, string name, ValueObjects.VehicleType type)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Type = type ?? throw new ArgumentNullException(nameof(type));
        }
    }
}