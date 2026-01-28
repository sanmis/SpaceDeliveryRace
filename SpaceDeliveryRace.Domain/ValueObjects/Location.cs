namespace SpaceDeliveryRace.Domain.ValueObjects
{
    public record Location
    {
        public string Name { get; }
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public Location(string name, double x, double y, double z)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Location name cannot be null or empty", nameof(name));

            Name = name;
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"{Name} ({X}, {Y}, {Z})";
        }
    }
}