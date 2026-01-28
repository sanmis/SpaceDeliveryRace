using Xunit;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Tests.Domain
{
    public class VehicleTypeTests
    {
        [Fact]
        public void Constructor_ValidName_CreatesVehicleType()
        {
            // Arrange
            var name = "HoverTruck";
            var capacity = 1000.0;

            // Act
            var vehicleType = new VehicleType(name, capacity);

            // Assert
            Assert.Equal(name, vehicleType.Name);
            Assert.Equal(capacity, vehicleType.Capacity);
        }

        [Fact]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            // Arrange
            var name = "";
            var capacity = 1000.0;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new VehicleType(name, capacity));
        }

        [Fact]
        public void Constructor_NullName_ThrowsArgumentException()
        {
            // Arrange
            string name = null;
            var capacity = 1000.0;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new VehicleType(name, capacity));
        }

        [Fact]
        public void Constructor_NegativeCapacity_ThrowsArgumentException()
        {
            // Arrange
            var name = "HoverTruck";
            var capacity = -100.0;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new VehicleType(name, capacity));
        }

        [Fact]
        public void Equality_SameNameAndCapacity_ReturnsTrue()
        {
            // Arrange
            var vehicleType1 = new VehicleType("HoverTruck", 1000.0);
            var vehicleType2 = new VehicleType("HoverTruck", 1000.0);

            // Act & Assert
            Assert.Equal(vehicleType1, vehicleType2);
            Assert.True(vehicleType1 == vehicleType2);
        }

        [Fact]
        public void Equality_DifferentCapacity_ReturnsFalse()
        {
            // Arrange
            var vehicleType1 = new VehicleType("HoverTruck", 1000.0);
            var vehicleType2 = new VehicleType("HoverTruck", 1500.0);

            // Act & Assert
            Assert.NotEqual(vehicleType1, vehicleType2);
            Assert.True(vehicleType1 != vehicleType2);
        }

        [Fact]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var vehicleType = new VehicleType("HoverTruck", 1000.0);

            // Act
            var result = vehicleType.ToString();

            // Assert
            Assert.Equal("HoverTruck (Capacity: 1000 kg)", result);
        }
    }
}