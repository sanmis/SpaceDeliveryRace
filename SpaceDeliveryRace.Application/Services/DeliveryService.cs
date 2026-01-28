using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.ValueObjects;
using SpaceDeliveryRace.Application.Interfaces;

namespace SpaceDeliveryRace.Application.Services
{
    public class DeliveryService
    {
        private readonly IDeliveryRepository _repository;
        private readonly IEventDispatcher _eventDispatcher;
        private readonly IDriverRepository _driverRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IRouteRepository _routeRepository;

        public DeliveryService(
            IDeliveryRepository repository, 
            IEventDispatcher eventDispatcher,
            IDriverRepository driverRepository,
            IVehicleRepository vehicleRepository,
            IRouteRepository routeRepository)
        {
            _repository = repository;
            _eventDispatcher = eventDispatcher;
            _driverRepository = driverRepository;
            _vehicleRepository = vehicleRepository;
            _routeRepository = routeRepository;
        }

        public async Task CreateDeliveryAsync(Guid deliveryId, Guid driverId, Guid vehicleId, Guid routeId)
        {
            // Validate that driver exists
            var driver = await _driverRepository.GetByIdAsync(driverId);
            if (driver == null)
                throw new ArgumentException($"Driver with id {driverId} not found", nameof(driverId));

            // Validate that vehicle exists
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
            if (vehicle == null)
                throw new ArgumentException($"Vehicle with id {vehicleId} not found", nameof(vehicleId));

            // Validate that route exists
            var route = await _routeRepository.GetByIdAsync(routeId);
            if (route == null)
                throw new ArgumentException($"Route with id {routeId} not found", nameof(routeId));

            var delivery = new Delivery(deliveryId, driverId, vehicleId, routeId);
            await _repository.SaveAsync(delivery, -1); // New delivery, no expected version
            await _eventDispatcher.DispatchAsync(delivery.UncommittedEvents.ToArray());
            delivery.MarkAllEventsCommitted();
        }

        public async Task StartDeliveryAsync(Guid deliveryId)
        {
            var delivery = await _repository.GetByIdAsync(deliveryId);
            if (delivery == null)
                throw new ArgumentException($"Delivery with id {deliveryId} not found", nameof(deliveryId));

            var expectedVersion = delivery.Version; // Version before StartDelivery
            delivery.StartDelivery();
            await _repository.SaveAsync(delivery, expectedVersion);
            await _eventDispatcher.DispatchAsync(delivery.UncommittedEvents.ToArray());
            
            delivery.MarkAllEventsCommitted();
        }

        public async Task ReachCheckpointAsync(Guid deliveryId, Checkpoint checkpoint)
        {
            var delivery = await _repository.GetByIdAsync(deliveryId);
            if (delivery == null)
                throw new ArgumentException($"Delivery with id {deliveryId} not found", nameof(deliveryId));

            var expectedVersion = delivery.Version; // Version before ReachCheckpoint
            delivery.ReachCheckpoint(checkpoint);
            await _repository.SaveAsync(delivery, expectedVersion);
            await _eventDispatcher.DispatchAsync(delivery.UncommittedEvents.ToArray());
            
            delivery.MarkAllEventsCommitted();
        }

        public async Task RecordIncidentAsync(Guid deliveryId, IncidentType type, Severity severity, string notes, TimeSpan? delay = null)
        {
            var delivery = await _repository.GetByIdAsync(deliveryId);
            if (delivery == null)
                throw new ArgumentException($"Delivery with id {deliveryId} not found", nameof(deliveryId));

            var expectedVersion = delivery.Version; // Version before RecordIncident
            delivery.RecordIncident(type, severity, notes, delay);
            await _repository.SaveAsync(delivery, expectedVersion);
            await _eventDispatcher.DispatchAsync(delivery.UncommittedEvents.ToArray());
            
            delivery.MarkAllEventsCommitted();
        }

        public async Task CompleteDeliveryAsync(Guid deliveryId)
        {
            var delivery = await _repository.GetByIdAsync(deliveryId);
            if (delivery == null)
                throw new ArgumentException($"Delivery with id {deliveryId} not found", nameof(deliveryId));

            var expectedVersion = delivery.Version; // Version before CompleteDelivery
            delivery.CompleteDelivery();
            await _repository.SaveAsync(delivery, expectedVersion);
            await _eventDispatcher.DispatchAsync(delivery.UncommittedEvents.ToArray());
            
            delivery.MarkAllEventsCommitted();
        }

        // Fleet management query methods
        public async Task<IReadOnlyList<Delivery>> GetAllDeliveriesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IReadOnlyList<Delivery>> GetDeliveriesByStatusAsync(DeliveryStatus status)
        {
            return await _repository.GetByStatusAsync(status);
        }

        public async Task<IReadOnlyList<Delivery>> GetDeliveriesByDriverAsync(Guid driverId)
        {
            return await _repository.GetByDriverAsync(driverId);
        }

        public async Task<IReadOnlyList<Delivery>> GetActiveDeliveriesAsync()
        {
            return await _repository.GetByStatusAsync(DeliveryStatus.InProgress);
        }

        public async Task<IReadOnlyList<Delivery>> GetNotStartedDeliveriesAsync()
        {
            return await _repository.GetByStatusAsync(DeliveryStatus.NotStarted);
        }

        public async Task<IReadOnlyList<Delivery>> GetCompletedDeliveriesAsync()
        {
            return await _repository.GetByStatusAsync(DeliveryStatus.Completed);
        }
    }
}