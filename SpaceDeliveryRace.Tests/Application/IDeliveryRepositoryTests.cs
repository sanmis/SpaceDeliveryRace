using Xunit;
using Moq;
using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Application.Interfaces;

namespace SpaceDeliveryRace.Tests.Application
{
    public class IDeliveryRepositoryTests
    {
        private readonly Mock<IDeliveryRepository> _mockRepository;

        public IDeliveryRepositoryTests()
        {
            _mockRepository = new Mock<IDeliveryRepository>();
        }

        [Fact]
        public async Task GetById_WithExistingId_ReturnsDelivery()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            var expectedDelivery = new Delivery(deliveryId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            
            _mockRepository.Setup(r => r.GetByIdAsync(deliveryId))
                .ReturnsAsync(expectedDelivery);

            // Act
            var result = await _mockRepository.Object.GetByIdAsync(deliveryId);

            // Assert
            Assert.Equal(expectedDelivery, result);
            _mockRepository.Verify(r => r.GetByIdAsync(deliveryId), Times.Once);
        }

        [Fact]
        public async Task GetById_WithNonExistentId_ReturnsNull()
        {
            // Arrange
            var deliveryId = Guid.NewGuid();
            
            _mockRepository.Setup(r => r.GetByIdAsync(deliveryId))
                .ReturnsAsync((Delivery?)null);

            // Act
            var result = await _mockRepository.Object.GetByIdAsync(deliveryId);

            // Assert
            Assert.Null(result);
            _mockRepository.Verify(r => r.GetByIdAsync(deliveryId), Times.Once);
        }

        [Fact]
        public async Task Save_WithCorrectVersion_Succeeds()
        {
            // Arrange
            var delivery = new Delivery(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            var expectedVersion = 0L;

            _mockRepository.Setup(r => r.SaveAsync(delivery, expectedVersion))
                .Returns(Task.CompletedTask);

            // Act
            await _mockRepository.Object.SaveAsync(delivery, expectedVersion);

            // Assert
            _mockRepository.Verify(r => r.SaveAsync(delivery, expectedVersion), Times.Once);
        }

        [Fact]
        public async Task Save_WithIncorrectVersion_ThrowsConcurrencyException()
        {
            // Arrange
            var delivery = new Delivery(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            var expectedVersion = 1L;
            var actualVersion = 2L;

            var expectedException = new ConcurrencyException("Version conflict", expectedVersion, actualVersion);
            
            _mockRepository.Setup(r => r.SaveAsync(delivery, expectedVersion))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ConcurrencyException>(
                () => _mockRepository.Object.SaveAsync(delivery, expectedVersion));

            Assert.Equal("Version conflict", exception.Message);
            Assert.Equal(expectedVersion, exception.ExpectedVersion);
            Assert.Equal(actualVersion, exception.ActualVersion);
            _mockRepository.Verify(r => r.SaveAsync(delivery, expectedVersion), Times.Once);
        }
    }

    public class ConcurrencyException : Exception
    {
        public long ExpectedVersion { get; }
        public long ActualVersion { get; }

        public ConcurrencyException(string message, long expectedVersion, long actualVersion) : base(message)
        {
            ExpectedVersion = expectedVersion;
            ActualVersion = actualVersion;
        }
    }
}