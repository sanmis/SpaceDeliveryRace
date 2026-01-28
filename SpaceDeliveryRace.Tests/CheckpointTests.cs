using Xunit;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Tests.Domain
{
    public class CheckpointTests
    {
        [Fact]
        public void Constructor_ValidLocation_CreatesCheckpoint()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var sequenceNumber = 1;

            // Act
            var checkpoint = new Checkpoint(location, sequenceNumber);

            // Assert
            Assert.Equal(location, checkpoint.Location);
            Assert.Equal(sequenceNumber, checkpoint.SequenceNumber);
        }

        [Fact]
        public void Constructor_NullLocation_ThrowsArgumentException()
        {
            // Arrange
            Location location = null;
            var sequenceNumber = 1;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Checkpoint(location, sequenceNumber));
        }

        [Fact]
        public void Constructor_ZeroSequenceNumber_ThrowsArgumentException()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var sequenceNumber = 0;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Checkpoint(location, sequenceNumber));
        }

        [Fact]
        public void Constructor_NegativeSequenceNumber_ThrowsArgumentException()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var sequenceNumber = -1;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Checkpoint(location, sequenceNumber));
        }

        [Fact]
        public void Equality_SameLocationAndSequence_ReturnsTrue()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var checkpoint1 = new Checkpoint(location, 1);
            var checkpoint2 = new Checkpoint(location, 1);

            // Act & Assert
            Assert.Equal(checkpoint1, checkpoint2);
            Assert.True(checkpoint1 == checkpoint2);
        }

        [Fact]
        public void Equality_DifferentSequenceNumber_ReturnsFalse()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var checkpoint1 = new Checkpoint(location, 1);
            var checkpoint2 = new Checkpoint(location, 2);

            // Act & Assert
            Assert.NotEqual(checkpoint1, checkpoint2);
            Assert.True(checkpoint1 != checkpoint2);
        }

        [Fact]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var location = new Location("Mars Station", 100.5, 200.3, 50.7);
            var checkpoint = new Checkpoint(location, 1);

            // Act
            var result = checkpoint.ToString();

            // Assert
            Assert.Equal("1: Mars Station (100.5, 200.3, 50.7)", result);
        }
    }
}