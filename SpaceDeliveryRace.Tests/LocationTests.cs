using Xunit;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Tests.Domain
{
    public class LocationTests
    {
        [Fact]
        public void Constructor_ValidCoordinates_CreatesLocation()
        {
            // Arrange
            var name = "Mars Station";
            var x = 100.5;
            var y = 200.3;
            var z = 50.7;

            // Act
            var location = new Location(name, x, y, z);

            // Assert
            Assert.Equal(name, location.Name);
            Assert.Equal(x, location.X);
            Assert.Equal(y, location.Y);
            Assert.Equal(z, location.Z);
        }

        [Fact]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            // Arrange
            var name = "";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Location(name, 0, 0, 0));
        }

        [Fact]
        public void Constructor_NullName_ThrowsArgumentException()
        {
            // Arrange
            string name = null;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Location(name, 0, 0, 0));
        }

        [Fact]
        public void Equality_SameCoordinates_ReturnsTrue()
        {
            // Arrange
            var location1 = new Location("Mars Station", 100.5, 200.3, 50.7);
            var location2 = new Location("Mars Station", 100.5, 200.3, 50.7);

            // Act & Assert
            Assert.Equal(location1, location2);
            Assert.True(location1 == location2);
        }

        [Fact]
        public void Equality_DifferentCoordinates_ReturnsFalse()
        {
            // Arrange
            var location1 = new Location("Mars Station", 100.5, 200.3, 50.7);
            var location2 = new Location("Earth Station", 100.5, 200.3, 50.7);

            // Act & Assert
            Assert.NotEqual(location1, location2);
            Assert.True(location1 != location2);
        }

        [Fact]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);

            // Act
            var result = location.ToString();

            // Assert
            Assert.Equal("Mars Station (100.5, 200.3, 50.7)", result);
        }
    }
}