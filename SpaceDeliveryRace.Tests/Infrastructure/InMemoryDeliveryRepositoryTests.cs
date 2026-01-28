using Xunit;
using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Infrastructure.Persistence;
using System.Linq;

namespace SpaceDeliveryRace.Tests.Infrastructure
{
    public class InMemoryDeliveryRepositoryTests
    {
        private readonly InMemoryDeliveryRepository _repository;

        public InMemoryDeliveryRepositoryTests()
        {
            _repository = new InMemoryDeliveryRepository();
        }

        [Fact]
        public async Task SaveAsync_NewDelivery_SavesSuccessfully()
        {
// Arrange
            var delivery = new Delivery(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(delivery, -1);

            // Act
            var result = await _repository.GetByIdAsync(delivery.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(delivery.Id, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentDelivery_ReturnsNull()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _repository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SaveAsync_ConcurrentUpdate_OneSucceedsOneFails()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var originalDelivery = new Delivery(deliveryId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(originalDelivery, 0);

            // Act - simulate concurrent modifications by creating separate instances
            var delivery1 = new Delivery(deliveryId, originalDelivery.DriverId, originalDelivery.VehicleId, originalDelivery.RouteId);
            var delivery2 = new Delivery(deliveryId, originalDelivery.DriverId, originalDelivery.VehicleId, originalDelivery.RouteId);

            delivery1.StartDelivery(); // Changes version to 1
            delivery2.StartDelivery(); // Also changes version to 1

            // First save should succeed
            await _repository.SaveAsync(delivery1, 0);

            // Second save should fail with concurrency exception
            var exception = await Assert.ThrowsAsync<ConcurrencyException>(
                () => _repository.SaveAsync(delivery2, 0));

            // Assert
            Assert.Contains("Version conflict", exception.Message);
            Assert.Equal(0, exception.ExpectedVersion);
            Assert.Equal(1, exception.ActualVersion);

            // Verify final state
            var finalDelivery = await _repository.GetByIdAsync(deliveryId);
            Assert.Equal(1, finalDelivery.Version);
        }

        [Fact]
        public async Task SaveAsync_CorrectVersion_Succeeds()
        {
            // Arrange
            var delivery = new Delivery(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(delivery, -1);
            delivery.StartDelivery(); 

            // Act - should save with expected version 0 (the stored version)
            await _repository.SaveAsync(delivery, 0);

            // Assert - should succeed
            var saved = await _repository.GetByIdAsync(delivery.Id);
            Assert.Equal(1, saved.Version);
        }

        [Fact]
        public async Task SaveAsync_IncorrectVersion_ThrowsConcurrencyException()
        {
            // Arrange
            var delivery = new Delivery(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(delivery, -1);

            // Act & Assert
            await Assert.ThrowsAsync<ConcurrencyException>(
                () => _repository.SaveAsync(delivery, 999)); // Wrong expected version
        }

        [Fact]
        public async Task SaveAsync_NullDelivery_ThrowsArgumentNullException()
        {
            // Act & Assert
await Assert.ThrowsAsync<ArgumentNullException>(
                () => _repository.SaveAsync(null, 0));
        }

        [Fact]
        public async Task SaveAsync_StaleVersionAfterSuccessfulOperation_ThrowsConcurrencyException()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            
            // Create delivery
            var delivery = new Delivery(deliveryId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(delivery, -1); // Create
            
            // Load fresh instance and start delivery - version becomes 1
            var freshDelivery = await _repository.GetByIdAsync(deliveryId);
            freshDelivery.StartDelivery();
            await _repository.SaveAsync(freshDelivery, 0); // Save version 1
            
            // Load another fresh instance and do checkpoint - version becomes 2
            var checkpointDelivery = await _repository.GetByIdAsync(deliveryId);
            checkpointDelivery.ReachCheckpoint(new SpaceDeliveryRace.Domain.ValueObjects.Checkpoint(
                new SpaceDeliveryRace.Domain.ValueObjects.Location("Test", 0, 0, 0), 1));
            await _repository.SaveAsync(checkpointDelivery, 1); // Save version 2
            
            // Get stale version (0) and try to record incident
            var staleDelivery = await _repository.GetByIdAsync(deliveryId);
            staleDelivery.RecordIncident(SpaceDeliveryRace.Domain.Enums.IncidentType.AsteroidField, 
                SpaceDeliveryRace.Domain.Enums.Severity.High, "Test incident", TimeSpan.FromMinutes(10));
            
            // Act & Assert - using stale version should fail
            var exception = await Assert.ThrowsAsync<ConcurrencyException>(
                () => _repository.SaveAsync(staleDelivery, 0));
            
            Assert.Equal(0, exception.ExpectedVersion);
            Assert.Equal(2, exception.ActualVersion);
        }

        [Fact]
        public async Task GetEventsAsync_AfterMultipleOperations_ReturnsContiguousSequenceNumbers()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            
            // Act - perform multiple operations on loaded instances each time
            var delivery = new Delivery(deliveryId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            await _repository.SaveAsync(delivery, -1); // Create
            
            var d1 = await _repository.GetByIdAsync(deliveryId);
            d1.StartDelivery();
            await _repository.SaveAsync(d1, 0); // Start - should be event #1
            
            var d2 = await _repository.GetByIdAsync(deliveryId);
            d2.ReachCheckpoint(new SpaceDeliveryRace.Domain.ValueObjects.Checkpoint(
                new SpaceDeliveryRace.Domain.ValueObjects.Location("Test", 0, 0, 0), 1));
            await _repository.SaveAsync(d2, 1); // Checkpoint - should be event #2
            
            var d3 = await _repository.GetByIdAsync(deliveryId);
            d3.RecordIncident(SpaceDeliveryRace.Domain.Enums.IncidentType.AsteroidField, 
                SpaceDeliveryRace.Domain.Enums.Severity.High, "Test incident", TimeSpan.FromMinutes(10));
            await _repository.SaveAsync(d3, 2); // Incident - should be event #3
            
            var d4 = await _repository.GetByIdAsync(deliveryId);
            d4.CompleteDelivery();
            await _repository.SaveAsync(d4, 3); // Complete - should be event #4
            
            // Get events from repository
            var events = await _repository.GetEventsAsync(deliveryId);
            
            // Assert - verify event sequence continuity
            Assert.Equal(4, events.Count);
			Assert.True(events.Select(e => e.SequenceNumber).SequenceEqual(Enumerable.Range(1, 4).Select(i => (long)i)));

			// Verify version matches event count
			var finalDelivery = await _repository.GetByIdAsync(deliveryId);
            Assert.Equal(4, finalDelivery.Version);
            Assert.Equal(events.Count, finalDelivery.Version);
            
            // Verify event types are correct
            Assert.IsType<DeliveryStarted>(events[0]);
            Assert.IsType<CheckpointReached>(events[1]);
            Assert.IsType<IncidentOccurred>(events[2]);
            Assert.IsType<DeliveryCompleted>(events[3]);
        }
    }
}