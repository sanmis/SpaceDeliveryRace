using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Models;
using SpaceDeliveryRace.Infrastructure.Persistence;
using Xunit;

namespace SpaceDeliveryRace.Tests.Infrastructure
{
    public class InMemoryDriverRepositoryTests
    {
        private readonly InMemoryDriverRepository _repository = new();

        [Fact]
        public async Task AddAsync_ShouldAddDriver_WhenDriverIsValid()
        {
            // Arrange
            var driver = new Driver(Guid.NewGuid(), "Test Driver");

            // Act
            await _repository.AddAsync(driver);

            // Assert
            var retrieved = await _repository.GetByIdAsync(driver.Id);
            Assert.NotNull(retrieved);
            Assert.Equal(driver.Name, retrieved!.Name);
        }

        [Fact]
        public async Task AddAsync_ShouldThrow_WhenDuplicateId()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            var driver1 = new Driver(driverId, "Driver 1");
            var driver2 = new Driver(driverId, "Driver 2");
            
            await _repository.AddAsync(driver1);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.AddAsync(driver2));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenDriverNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _repository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllDrivers()
        {
            // Arrange
            var driver1 = new Driver(Guid.NewGuid(), "Driver 1");
            var driver2 = new Driver(Guid.NewGuid(), "Driver 2");
            await _repository.AddAsync(driver1);
            await _repository.AddAsync(driver2);

            // Act
            var allDrivers = await _repository.GetAllAsync();

            // Assert
            Assert.Equal(2, allDrivers.Count);
            Assert.Contains(allDrivers, d => d.Id == driver1.Id);
            Assert.Contains(allDrivers, d => d.Id == driver2.Id);
        }
    }
}