using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Application.EventHandlers;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.ValueObjects;
using SpaceDeliveryRace.Domain.Enums;
using Xunit;

namespace SpaceDeliveryRace.Tests.Application
{
    public class DeliveryEventLoggerTests
    {
        private readonly DeliveryEventLogger _handler = new();

        [Fact]
        public async Task HandleAsync_ShouldLogDeliveryStarted()
        {
            // Arrange
            var evt = new DeliveryStarted(1, DateTime.UtcNow, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            using var consoleOutput = new ConsoleOutputCapture();

            // Act
            await _handler.HandleAsync(evt);

            // Assert
            var output = consoleOutput.GetOutput();
            Assert.Contains("[LOG]", output);
            Assert.Contains("started", output);
            Assert.Contains(evt.DeliveryId.ToString(), output);
        }

        [Fact]
        public async Task HandleAsync_ShouldLogCheckpointReached()
        {
            // Arrange
            var checkpoint = new Checkpoint(new Location("Test Location", 1.0, 2.0, 3.0), 1);
            var evt = new CheckpointReached(1, DateTime.UtcNow, Guid.NewGuid(), checkpoint);
            using var consoleOutput = new ConsoleOutputCapture();

            // Act
            await _handler.HandleAsync(evt);

            // Assert
            var output = consoleOutput.GetOutput();
            Assert.Contains("[LOG]", output);
            Assert.Contains("checkpoint", output);
            Assert.Contains("1", output);
        }

        [Fact]
        public async Task HandleAsync_ShouldLogIncidentOccurred()
        {
            // Arrange
            var evt = new IncidentOccurred(1, DateTime.UtcNow, Guid.NewGuid(), IncidentType.AsteroidField, Severity.High, "Test incident", TimeSpan.FromMinutes(10));
            using var consoleOutput = new ConsoleOutputCapture();

            // Act
            await _handler.HandleAsync(evt);

            // Assert
            var output = consoleOutput.GetOutput();
            Assert.Contains("[LOG]", output);
            Assert.Contains("incident", output);
            Assert.Contains("AsteroidField", output);
            Assert.Contains("High", output);
            Assert.Contains("Test incident", output);
        }

        [Fact]
        public async Task HandleAsync_ShouldLogDeliveryCompleted()
        {
            // Arrange
            var evt = new DeliveryCompleted(1, DateTime.UtcNow, Guid.NewGuid(), TimeSpan.FromHours(5));
            using var consoleOutput = new ConsoleOutputCapture();

            // Act
            await _handler.HandleAsync(evt);

            // Assert
            var output = consoleOutput.GetOutput();
            Assert.Contains("[LOG]", output);
            Assert.Contains("completed", output);
        }

        // Helper class to capture console output for testing
        private class ConsoleOutputCapture : IDisposable
        {
            private readonly StringWriter _stringWriter;
            private readonly TextWriter _originalOutput;

            public ConsoleOutputCapture()
            {
                _stringWriter = new StringWriter();
                _originalOutput = Console.Out;
                Console.SetOut(_stringWriter);
            }

            public string GetOutput() => _stringWriter.ToString();

            public void Dispose()
            {
                Console.SetOut(_originalOutput);
                _stringWriter.Dispose();
            }
        }
    }
}