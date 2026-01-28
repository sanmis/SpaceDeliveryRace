using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Models;
using System.Collections.Concurrent;

namespace SpaceDeliveryRace.Infrastructure.Persistence
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<Guid, Vehicle> _vehicles = new();

        public Task AddAsync(Vehicle vehicle)
        {
            if (vehicle == null)
                throw new ArgumentNullException(nameof(vehicle));

            if (!_vehicles.TryAdd(vehicle.Id, vehicle))
                throw new InvalidOperationException($"Vehicle with ID {vehicle.Id} already exists");

            return Task.CompletedTask;
        }

        public Task<Vehicle?> GetByIdAsync(Guid id)
        {
            _vehicles.TryGetValue(id, out var vehicle);
            return Task.FromResult(vehicle);
        }

        public Task<IReadOnlyList<Vehicle>> GetAllAsync()
        {
            var vehicles = _vehicles.Values.ToList().AsReadOnly();
            return Task.FromResult<IReadOnlyList<Vehicle>>(vehicles);
        }
    }
}