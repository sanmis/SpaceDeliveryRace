using Xunit;
using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.Tests.Domain
{
    public class DomainEventTests
    {
        [Fact]
        public void DeliveryStarted_CreatesEventCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var sequenceNumber = 1L;
            var timestamp = DateTime.UtcNow;
            var driverId = Guid.NewGuid();
            var vehicleId = Guid.NewGuid();

            // Act
            var domainEvent = new DeliveryStarted(sequenceNumber, timestamp, deliveryId, driverId, vehicleId);

            // Assert
            Assert.Equal(sequenceNumber, domainEvent.SequenceNumber);
            Assert.Equal(timestamp, domainEvent.Timestamp);
            Assert.Equal(deliveryId, domainEvent.DeliveryId);
            Assert.Equal(driverId, domainEvent.DriverId);
            Assert.Equal(vehicleId, domainEvent.VehicleId);
        }

        [Fact]
        public void CheckpointReached_CreatesEventCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var sequenceNumber = 2L;
            var timestamp = DateTime.UtcNow;
            var checkpoint = new Checkpoint(
                new Location("Mars Station", 100.5, 200.3, 50.7), 
                1);

            // Act
            var domainEvent = new CheckpointReached(sequenceNumber, timestamp, deliveryId, checkpoint);

            // Assert
            Assert.Equal(sequenceNumber, domainEvent.SequenceNumber);
            Assert.Equal(timestamp, domainEvent.Timestamp);
            Assert.Equal(deliveryId, domainEvent.DeliveryId);
            Assert.Equal(checkpoint, domainEvent.Checkpoint);
        }

        [Fact]
        public void IncidentOccurred_CreatesEventCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var sequenceNumber = 3L;
            var timestamp = DateTime.UtcNow;
            var incidentType = IncidentType.AsteroidField;
            var severity = Severity.High;
            var notes = "Hit asteroid field, minor damage";
            var delay = TimeSpan.FromMinutes(30);

            // Act
            var domainEvent = new IncidentOccurred(sequenceNumber, timestamp, deliveryId, incidentType, severity, notes, delay);

            // Assert
            Assert.Equal(sequenceNumber, domainEvent.SequenceNumber);
            Assert.Equal(timestamp, domainEvent.Timestamp);
            Assert.Equal(deliveryId, domainEvent.DeliveryId);
            Assert.Equal(incidentType, domainEvent.Type);
            Assert.Equal(severity, domainEvent.Severity);
            Assert.Equal(notes, domainEvent.Notes);
            Assert.Equal(delay, domainEvent.Delay);
        }

        [Fact]
        public void IncidentOccurred_WithoutDelay_CreatesEventCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var sequenceNumber = 3L;
            var timestamp = DateTime.UtcNow;
            var incidentType = IncidentType.CosmicStorm;
            var severity = Severity.Medium;
            var notes = "Passed through cosmic storm";

            // Act
            var domainEvent = new IncidentOccurred(sequenceNumber, timestamp, deliveryId, incidentType, severity, notes);

            // Assert
            Assert.Equal(sequenceNumber, domainEvent.SequenceNumber);
            Assert.Equal(timestamp, domainEvent.Timestamp);
            Assert.Equal(deliveryId, domainEvent.DeliveryId);
            Assert.Equal(incidentType, domainEvent.Type);
            Assert.Equal(severity, domainEvent.Severity);
            Assert.Equal(notes, domainEvent.Notes);
            Assert.Null(domainEvent.Delay);
        }

        [Fact]
        public void DeliveryCompleted_CreatesEventCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var sequenceNumber = 4L;
            var timestamp = DateTime.UtcNow;
            var duration = TimeSpan.FromHours(8);

            // Act
            var domainEvent = new DeliveryCompleted(sequenceNumber, timestamp, deliveryId, duration);

            // Assert
            Assert.Equal(sequenceNumber, domainEvent.SequenceNumber);
            Assert.Equal(timestamp, domainEvent.Timestamp);
            Assert.Equal(deliveryId, domainEvent.DeliveryId);
            Assert.Equal(duration, domainEvent.Duration);
        }
    }
}