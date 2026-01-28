namespace SpaceDeliveryRace.Domain.ValueObjects
{
    public record VehicleType
    {
        public string Name { get; }
        public double Capacity { get; } // in kg

        public VehicleType(string name, double capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Vehicle type name cannot be null or empty", nameof(name));

            if (capacity <= 0)
                throw new ArgumentException("Vehicle capacity must be positive", nameof(capacity));

            Name = name;
            Capacity = capacity;
        }

        public override string ToString()
        {
            return $"{Name} (Capacity: {Capacity} kg)";
        }

        // Static factory methods for common vehicle types
        public static VehicleType RocketVan() => new VehicleType("RocketVan", 5000.0);
        public static VehicleType HoverTruck() => new VehicleType("HoverTruck", 3000.0);
        public static VehicleType CargoHauler(double capacity) => new VehicleType("CargoHauler", capacity);
        public static VehicleType SpaceFreighter(double capacity) => new VehicleType("SpaceFreighter", capacity);
        public static VehicleType Shuttle() => new VehicleType("Shuttle", 1500.0);
    }
}