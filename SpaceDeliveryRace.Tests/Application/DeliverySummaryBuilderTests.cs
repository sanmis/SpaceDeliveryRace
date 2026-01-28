using Xunit;
using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;
using SpaceDeliveryRace.Application.ReadModels;
using SpaceDeliveryRace.Application.Services;

namespace SpaceDeliveryRace.Tests.Application
{
    public class DeliverySummaryBuilderTests
    {
        private readonly DeliverySummaryBuilder _builder = new DeliverySummaryBuilder();

        [Fact]
        public void BuildFromEvents_CompletedDelivery_ReturnsCorrectSummary()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var startedAt = DateTime.UtcNow.AddHours(-2);
            var completedAt = DateTime.UtcNow;
            
            var events = new IDomainEvent[]
            {
                new DeliveryStarted(1, startedAt, deliveryId, Guid.NewGuid(), Guid.NewGuid()),
                new CheckpointReached(2, startedAt.AddMinutes(30), deliveryId, new Checkpoint(new Location("Checkpoint 1", 0, 0, 0), 1)),
                new IncidentOccurred(3, startedAt.AddHours(1), deliveryId, IncidentType.AsteroidField, Severity.High, "Hit asteroid field", TimeSpan.FromMinutes(30)),
                new CheckpointReached(4, startedAt.AddHours(1.5), deliveryId, new Checkpoint(new Location("Checkpoint 2", 0, 0, 0), 2)),
                new DeliveryCompleted(5, completedAt, deliveryId, TimeSpan.FromHours(2))
            };

            // Act
            var summary = _builder.BuildFromEvents(deliveryId.ToString(), events);

            // Assert
            Assert.Equal(deliveryId, summary.DeliveryId);
            Assert.Equal(TimeSpan.FromHours(2).TotalMinutes, summary.TotalDuration.TotalMinutes, 2);
            Assert.Equal(2, summary.CheckpointsReached);
            Assert.Equal(1, summary.IncidentsCount);
            Assert.Equal(TimeSpan.FromMinutes(30).TotalMinutes, summary.TotalDelay.TotalMinutes, 2);
            Assert.Equal(DeliveryStatus.Completed, summary.FinalStatus);
            Assert.Equal(completedAt, summary.CompletedAt);
            Assert.Equal(1, summary.IncidentsByType[IncidentType.AsteroidField]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.High]);
        }

        [Fact]
        public void BuildFromEvents_DeliveryInProgress_ReturnsCorrectSummary()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var startedAt = DateTime.UtcNow.AddMinutes(-30);
            
            var events = new IDomainEvent[]
            {
                new DeliveryStarted(1, startedAt, deliveryId, Guid.NewGuid(), Guid.NewGuid()),
                new CheckpointReached(2, startedAt.AddMinutes(10), deliveryId, new Checkpoint(new Location("Checkpoint 1", 0, 0, 0), 1)),
                new IncidentOccurred(3, startedAt.AddMinutes(20), deliveryId, IncidentType.CosmicStorm, Severity.Medium, "Storm encountered", TimeSpan.FromMinutes(15))
            };

            // Act
            var summary = _builder.BuildFromEvents(deliveryId.ToString(), events);

            // Assert
            Assert.Equal(deliveryId, summary.DeliveryId);
            Assert.True(summary.TotalDuration > TimeSpan.Zero); // Still in progress
            Assert.Equal(1, summary.CheckpointsReached);
            Assert.Equal(1, summary.IncidentsCount);
            Assert.Equal(TimeSpan.FromMinutes(15).TotalMinutes, summary.TotalDelay.TotalMinutes, 2);
            Assert.Equal(DeliveryStatus.InProgress, summary.FinalStatus);
            Assert.Equal(1, summary.IncidentsByType[IncidentType.CosmicStorm]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.Medium]);
        }

        [Fact]
        public void BuildFromEvents_NoEvents_ReturnsEmptySummary()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var events = new IDomainEvent[] { };

            // Act
            var summary = _builder.BuildFromEvents(deliveryId.ToString(), events);

            // Assert
            Assert.Equal(deliveryId, summary.DeliveryId);
            Assert.Equal(TimeSpan.Zero, summary.TotalDuration);
            Assert.Equal(0, summary.CheckpointsReached);
            Assert.Equal(0, summary.IncidentsCount);
            Assert.Equal(TimeSpan.Zero, summary.TotalDelay);
            Assert.Equal(DeliveryStatus.NotStarted, summary.FinalStatus);
            Assert.Empty(summary.IncidentsByType);
            Assert.Empty(summary.IncidentsBySeverity);
        }

        [Fact]
        public void BuildFromEvents_MultipleIncidentsGroupsCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var startedAt = DateTime.UtcNow.AddHours(-3);
            
            var events = new IDomainEvent[]
            {
                new DeliveryStarted(1, startedAt, deliveryId, Guid.NewGuid(), Guid.NewGuid()),
                new IncidentOccurred(2, startedAt.AddMinutes(30), deliveryId, IncidentType.AsteroidField, Severity.High, "Asteroid hit", TimeSpan.FromMinutes(20)),
                new IncidentOccurred(3, startedAt.AddMinutes(60), deliveryId, IncidentType.AsteroidField, Severity.Low, "Small debris", TimeSpan.FromMinutes(5)),
                new IncidentOccurred(4, startedAt.AddMinutes(90), deliveryId, IncidentType.CosmicStorm, Severity.Medium, "Storm warning", null),
                new IncidentOccurred(5, startedAt.AddMinutes(120), deliveryId, IncidentType.MechanicalFailure, Severity.Critical, "Engine failure", TimeSpan.FromHours(1)),
                new DeliveryCompleted(6, startedAt.AddHours(3), deliveryId, TimeSpan.FromHours(3))
            };

            // Act
            var summary = _builder.BuildFromEvents(deliveryId.ToString(), events);

            // Assert
            Assert.Equal(4, summary.IncidentsCount);
            Assert.Equal(2, summary.IncidentsByType[IncidentType.AsteroidField]);
            Assert.Equal(1, summary.IncidentsByType[IncidentType.CosmicStorm]);
            Assert.Equal(1, summary.IncidentsByType[IncidentType.MechanicalFailure]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.High]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.Medium]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.Low]);
            Assert.Equal(1, summary.IncidentsBySeverity[Severity.Critical]);
            Assert.Equal((TimeSpan.FromHours(1) + TimeSpan.FromMinutes(25)).TotalMinutes, summary.TotalDelay.TotalMinutes, 2); // 60min + 5min + 60min = 1h25m
        }

        [Fact]
        public void BuildFromEvents_CalculatesDurationCorrectly()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var startedAt = new DateTime(2023, 1, 1, 12, 0, 0);
            var completedAt = new DateTime(2023, 1, 1, 15, 30, 0); // 3h 30m later
            
            var events = new IDomainEvent[]
            {
                new DeliveryStarted(1, startedAt, deliveryId, Guid.NewGuid(), Guid.NewGuid()),
                new DeliveryCompleted(2, completedAt, deliveryId, TimeSpan.FromHours(3.5))
            };

            // Act
            var summary = _builder.BuildFromEvents(deliveryId.ToString(), events);

            // Assert
            Assert.Equal(TimeSpan.FromHours(3.5).TotalMinutes, summary.TotalDuration.TotalMinutes, 2);
            Assert.Equal(completedAt, summary.CompletedAt);
        }
    }
}