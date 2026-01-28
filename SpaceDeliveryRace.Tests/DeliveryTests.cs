using Xunit;
using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;
using SpaceDeliveryRace.Domain.Entities;

namespace SpaceDeliveryRace.Tests.Domain
{
    public class DeliveryTests
    {
        private readonly Guid _deliveryId = Guid.NewGuid();
        private readonly Guid _driverId = Guid.NewGuid();
        private readonly Guid _vehicleId = Guid.NewGuid();
        private readonly Guid _routeId = Guid.NewGuid();

        [Fact]
        public void Constructor_WithValidParameters_CreatesDelivery()
        {
            // Arrange & Act
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);

            // Assert
            Assert.Equal(_deliveryId, delivery.Id);
            Assert.Equal(_driverId, delivery.DriverId);
            Assert.Equal(_vehicleId, delivery.VehicleId);
            Assert.Equal(_routeId, delivery.RouteId);
            Assert.Equal(DeliveryStatus.NotStarted, delivery.Status);
            Assert.Equal(0, delivery.Version);
            Assert.Empty(delivery.UncommittedEvents);
        }

        [Fact]
        public void StartDelivery_WhenNotStarted_UpdatesStatusAndRaisesEvent()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);

            // Act
            delivery.StartDelivery();

            // Assert
            Assert.Equal(DeliveryStatus.InProgress, delivery.Status);
            // Version is now managed by repository, domain methods don't increment it
            Assert.Equal(0, delivery.Version); // Stays 0 until saved by repository
            
            var uncommittedEvents = delivery.UncommittedEvents.ToList();
            Assert.Single(uncommittedEvents);
            
            var startedEvent = Assert.IsType<DeliveryStarted>(uncommittedEvents[0]);
            // Sequence number is set by repository, domain uses 0 as placeholder
            Assert.Equal(0L, startedEvent.SequenceNumber);
            Assert.Equal(_deliveryId, startedEvent.DeliveryId);
            Assert.Equal(_driverId, startedEvent.DriverId);
            Assert.Equal(_vehicleId, startedEvent.VehicleId);
        }

[Fact]
        public void ReachCheckpoint_BeforeStarted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            var checkpoint = new Checkpoint(
                new Location("Mars Station", 100.5, 200.3, 50.7), 
                1);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => delivery.ReachCheckpoint(checkpoint));
        }

[Fact]
        public void ReachCheckpoint_WhenInProgress_AddsEvent()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.MarkAllEventsCommitted(); // Clear previous events
            
            var checkpoint = new Checkpoint(
                new Location("Mars Station", 100.5, 200.3, 50.7), 
                1);

            // Act
            delivery.ReachCheckpoint(checkpoint);

            // Assert
            Assert.Equal(DeliveryStatus.InProgress, delivery.Status);
            // Version is managed by repository
            Assert.Equal(0, delivery.Version);
            
            var uncommittedEvents = delivery.UncommittedEvents.ToList();
            Assert.Single(uncommittedEvents); // Only checkpoint event
            
            var checkpointEvent = Assert.IsType<CheckpointReached>(uncommittedEvents[0]);
            // Sequence number is set by repository
            Assert.Equal(0L, checkpointEvent.SequenceNumber);
            Assert.Equal(_deliveryId, checkpointEvent.DeliveryId);
            Assert.Equal(checkpoint, checkpointEvent.Checkpoint);
        }

        [Fact]
        public void ReachCheckpoint_AfterCompleted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.CompleteDelivery();
            
            var checkpoint = new Checkpoint(
                new Location("Mars Station", 100.5, 200.3, 50.7), 
                1);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => delivery.ReachCheckpoint(checkpoint));
        }

        [Fact]
        public void RecordIncident_WhenInProgress_AddsEvent()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.MarkAllEventsCommitted(); // Clear previous events

            // Act
            delivery.RecordIncident(IncidentType.AsteroidField, Severity.High, "Hit asteroid field", TimeSpan.FromMinutes(30));

            // Assert
            Assert.Equal(DeliveryStatus.InProgress, delivery.Status);
            // Version is managed by repository
            Assert.Equal(0, delivery.Version);
            
            var uncommittedEvents = delivery.UncommittedEvents.ToList();
            Assert.Single(uncommittedEvents); // Only the incident event
            
            var incidentEvent = Assert.IsType<IncidentOccurred>(uncommittedEvents[0]);
            Assert.Equal(0L, incidentEvent.SequenceNumber);
            Assert.Equal(_deliveryId, incidentEvent.DeliveryId);
            Assert.Equal(IncidentType.AsteroidField, incidentEvent.Type);
            Assert.Equal(Severity.High, incidentEvent.Severity);
            Assert.Equal("Hit asteroid field", incidentEvent.Notes);
            Assert.Equal(TimeSpan.FromMinutes(30), incidentEvent.Delay);
        }

        [Fact]
        public void RecordIncident_BeforeStarted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => 
                delivery.RecordIncident(IncidentType.AsteroidField, Severity.High, "Hit asteroid field"));
        }

        [Fact]
        public void RecordIncident_AfterCompleted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.CompleteDelivery();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => 
                delivery.RecordIncident(IncidentType.AsteroidField, Severity.High, "Hit asteroid field"));
        }

        [Fact]
        public void CompleteDelivery_WhenInProgress_UpdatesStatusAndRaisesEvent()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.MarkAllEventsCommitted();

            // Act
            delivery.CompleteDelivery();

            // Assert
            Assert.Equal(DeliveryStatus.Completed, delivery.Status);
            // Version is managed by repository
            Assert.Equal(0, delivery.Version);
            
            var uncommittedEvents = delivery.UncommittedEvents.ToList();
            Assert.Single(uncommittedEvents);
            
            var completedEvent = Assert.IsType<DeliveryCompleted>(uncommittedEvents[0]);
            // Sequence number is set by repository
            Assert.Equal(0L, completedEvent.SequenceNumber);
            Assert.Equal(_deliveryId, completedEvent.DeliveryId);
            Assert.True(completedEvent.Duration > TimeSpan.Zero);
        }

        [Fact]
        public void CompleteDelivery_WhenNotStarted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => delivery.CompleteDelivery());
        }

        [Fact]
        public void CompleteDelivery_WhenAlreadyCompleted_ThrowsException()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            delivery.CompleteDelivery();
            delivery.MarkAllEventsCommitted();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => delivery.CompleteDelivery());
        }

        [Fact]
        public void MarkAllEventsCommitted_ClearsUncommittedEvents()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            delivery.StartDelivery();
            Assert.NotEmpty(delivery.UncommittedEvents);

            // Act
            delivery.MarkAllEventsCommitted();

            // Assert
            Assert.Empty(delivery.UncommittedEvents);
        }

        [Fact]
        public void Version_ManagedByRepository_RemainsZeroUntilSaved()
        {
            // Arrange
            var delivery = new Delivery(_deliveryId, _driverId, _vehicleId, _routeId);
            Assert.Equal(0, delivery.Version);

            // Act - domain methods should not change version
            delivery.StartDelivery();
            Assert.Equal(0, delivery.Version);

            delivery.RecordIncident(IncidentType.CosmicStorm, Severity.Medium, "Storm encountered");
            Assert.Equal(0, delivery.Version);

            delivery.ReachCheckpoint(new Checkpoint(new Location("Checkpoint", 0, 0, 0), 1));
            Assert.Equal(0, delivery.Version);

            delivery.CompleteDelivery();
            Assert.Equal(0, delivery.Version);

            // Version is now managed by repository, not domain
        }
    }
}