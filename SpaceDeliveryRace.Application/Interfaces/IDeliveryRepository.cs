using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.Models;
using SpaceDeliveryRace.Domain.Enums;

namespace SpaceDeliveryRace.Application.Interfaces
{
    public interface IDeliveryRepository
    {
        Task<Delivery?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<IDomainEvent>> GetEventsAsync(Guid id);
        Task SaveAsync(Delivery delivery, long expectedVersion);
        Task<IReadOnlyList<Delivery>> GetAllAsync();
        Task<IReadOnlyList<Delivery>> GetByStatusAsync(DeliveryStatus status);
        Task<IReadOnlyList<Delivery>> GetByDriverAsync(Guid driverId);
    }

    public interface IEventDispatcher
    {
        Task DispatchAsync(params IDomainEvent[] events);
        void Register<TEvent>(IEventHandler<TEvent> handler);
    }

    // Generic event handler interface
    public interface IEventHandler<TEvent>
    {
        Task HandleAsync(TEvent evt);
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

    // Generic repository interface for master data management
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task<T?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<T>> GetAllAsync();
    }

    // Specific repository interfaces for master data
    public interface IDriverRepository : IRepository<Driver> { }
    public interface IVehicleRepository : IRepository<Vehicle> { }
    public interface IRouteRepository : IRepository<Route> { }
}