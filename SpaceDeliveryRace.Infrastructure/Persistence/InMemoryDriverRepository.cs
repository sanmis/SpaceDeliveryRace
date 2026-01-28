using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Models;
using System.Collections.Concurrent;

namespace SpaceDeliveryRace.Infrastructure.Persistence
{
    public class InMemoryDriverRepository : IDriverRepository
    {
        private readonly ConcurrentDictionary<Guid, Driver> _drivers = new();

        public Task AddAsync(Driver driver)
        {
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));

            if (!_drivers.TryAdd(driver.Id, driver))
                throw new InvalidOperationException($"Driver with ID {driver.Id} already exists");

            return Task.CompletedTask;
        }

        public Task<Driver?> GetByIdAsync(Guid id)
        {
            _drivers.TryGetValue(id, out var driver);
            return Task.FromResult(driver);
        }

        public Task<IReadOnlyList<Driver>> GetAllAsync()
        {
            var drivers = _drivers.Values.ToList().AsReadOnly();
            return Task.FromResult<IReadOnlyList<Driver>>(drivers);
        }
    }
}