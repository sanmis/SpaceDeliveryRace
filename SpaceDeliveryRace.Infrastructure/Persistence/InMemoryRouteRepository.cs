using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Models;
using System.Collections.Concurrent;

namespace SpaceDeliveryRace.Infrastructure.Persistence
{
    public class InMemoryRouteRepository : IRouteRepository
    {
        private readonly ConcurrentDictionary<Guid, Route> _routes = new();

        public Task AddAsync(Route route)
        {
            if (route == null)
                throw new ArgumentNullException(nameof(route));

            if (!_routes.TryAdd(route.Id, route))
                throw new InvalidOperationException($"Route with ID {route.Id} already exists");

            return Task.CompletedTask;
        }

        public Task<Route?> GetByIdAsync(Guid id)
        {
            _routes.TryGetValue(id, out var route);
            return Task.FromResult(route);
        }

        public Task<IReadOnlyList<Route>> GetAllAsync()
        {
            var routes = _routes.Values.ToList().AsReadOnly();
            return Task.FromResult<IReadOnlyList<Route>>(routes);
        }
    }
}