using SpaceDeliveryRace.Domain.Entities;
using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.Models;
using SpaceDeliveryRace.Application.Services;
using SpaceDeliveryRace.Application.ReadModels;
using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Application.EventHandlers;
using SpaceDeliveryRace.Infrastructure.Persistence;
using SpaceDeliveryRace.Infrastructure.Events;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.ConsoleApp;

class Program
{

    private static (DeliveryService service, DeliverySummaryBuilder summaryBuilder, IDeliveryRepository repository, IEventDispatcher eventDispatcher, IDriverRepository driverRepository, IVehicleRepository vehicleRepository, IRouteRepository routeRepository, DeliveryMetricsHandler metricsHandler) BuildServices()
    {
        var deliveryRepository = new InMemoryDeliveryRepository();
        var driverRepository = new InMemoryDriverRepository();
        var vehicleRepository = new InMemoryVehicleRepository();
        var routeRepository = new InMemoryRouteRepository();
        
        var eventDispatcher = new InProcessEventDispatcher();
        
        // Register event handlers
        var eventLogger = new DeliveryEventLogger();
        var metricsHandler = new DeliveryMetricsHandler();
        
        eventDispatcher.Register<DeliveryStarted>(eventLogger);
        eventDispatcher.Register<CheckpointReached>(eventLogger);
        eventDispatcher.Register<IncidentOccurred>(eventLogger);
        eventDispatcher.Register<DeliveryCompleted>(eventLogger);
        eventDispatcher.Register<IncidentOccurred>(metricsHandler);
        
        var deliveryService = new DeliveryService(deliveryRepository, eventDispatcher, driverRepository, vehicleRepository, routeRepository);
        var summaryBuilder = new DeliverySummaryBuilder();
        
        return (deliveryService, summaryBuilder, deliveryRepository, eventDispatcher, driverRepository, vehicleRepository, routeRepository, metricsHandler);
    }
    static async Task Main(string[] args)
    {
        Console.WriteLine("Welcome to Galactic Delivery Race!\n");

        // Setup infrastructure using service builder
        var (deliveryService, summaryBuilder, repository, eventDispatcher, driverRepository, vehicleRepository, routeRepository, metricsHandler) = BuildServices();

        // Seed master data and demonstrate management capabilities
        Console.WriteLine("Setting up master data repositories...\n");
        await SeedMasterDataAsync(driverRepository, vehicleRepository, routeRepository);
        
        // Get reference data from repositories
        var drivers = await driverRepository.GetAllAsync();
        var vehicles = await vehicleRepository.GetAllAsync();
        var routes = await routeRepository.GetAllAsync();
        
        Console.WriteLine($"Available Drivers: {drivers.Count}");
        Console.WriteLine($"Available Vehicles: {vehicles.Count}");
        Console.WriteLine($"Available Routes: {routes.Count}\n");
        
        // Use first available entities for demo
        var driver = drivers.First();
        var vehicle = vehicles.First();
        var route = routes.First();

        // First delivery - successful journey
        Console.WriteLine("\nStarting Delivery #1: Earth to Mars Route");
        var delivery1Id = Guid.NewGuid();
        
        try
        {
            await deliveryService.CreateDeliveryAsync(delivery1Id, driver.Id, vehicle.Id, route.Id);
            await Task.Delay(100); // Small delay between operations
            await deliveryService.StartDeliveryAsync(delivery1Id);
            await Task.Delay(200); // Simulate travel time
            await deliveryService.ReachCheckpointAsync(delivery1Id, route.Checkpoints[0]);
            await Task.Delay(300); // Simulate travel time
            await deliveryService.ReachCheckpointAsync(delivery1Id, route.Checkpoints[1]);
            await Task.Delay(100); // Final processing time
            await deliveryService.CompleteDeliveryAsync(delivery1Id);

            var summary1 = await GetDeliverySummary(repository, summaryBuilder, delivery1Id.ToString());
            PrintDeliverySummary("Delivery #1", summary1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Error in Delivery #1: {ex.Message}");
        }

        // Second delivery - with incidents
        Console.WriteLine("\nStarting Delivery #2: Mars to Europa Route");
        var delivery2Id = Guid.NewGuid();
        
        try
        {
            await deliveryService.CreateDeliveryAsync(delivery2Id, driver.Id, vehicle.Id, route.Id);
            await Task.Delay(100);
            await deliveryService.StartDeliveryAsync(delivery2Id);
            await Task.Delay(250);
            await deliveryService.ReachCheckpointAsync(delivery2Id, route.Checkpoints[0]);
            
            // Add some incidents
            await deliveryService.RecordIncidentAsync(delivery2Id, IncidentType.AsteroidField, Severity.High, "Encountered small asteroid field", TimeSpan.FromMinutes(20));
            await deliveryService.RecordIncidentAsync(delivery2Id, IncidentType.CosmicStorm, Severity.Medium, "Cosmic storm warnings", TimeSpan.FromMinutes(10));
            
            await Task.Delay(350);
            await deliveryService.ReachCheckpointAsync(delivery2Id, route.Checkpoints[1]);
            await Task.Delay(400);
            await deliveryService.ReachCheckpointAsync(delivery2Id, route.Checkpoints[2]);
            await Task.Delay(150);
            
            await deliveryService.CompleteDeliveryAsync(delivery2Id);

            var summary2 = await GetDeliverySummary(repository, summaryBuilder, delivery2Id.ToString());
            PrintDeliverySummary("Delivery #2", summary2);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Error in Delivery #2: {ex.Message}");
        }

        // Third delivery - in progress (not completed)
        Console.WriteLine("\nStarting Delivery #3: Mars Station to Phobos Route");
        var delivery3Id = Guid.NewGuid();
        
        // Add the Mars-Phobos route to repository
        var route3 = DemoDataFactory.CreateRouteMarsStationToPhobos();
        await routeRepository.AddAsync(route3);
        
        // Use existing driver and vehicle for variety
        var availableDrivers = await driverRepository.GetAllAsync();
        var availableVehicles = await vehicleRepository.GetAllAsync();
        var driver3 = availableDrivers.Last(); // Use Sarah Starlight
        var vehicle3 = availableVehicles.Last(); // Use Cosmic Hauler
        
        try
        {
            await deliveryService.CreateDeliveryAsync(delivery3Id, driver3.Id, vehicle3.Id, route3.Id);
            await Task.Delay(100);
            await deliveryService.StartDeliveryAsync(delivery3Id);
            await Task.Delay(200);
            await deliveryService.RecordIncidentAsync(delivery3Id, IncidentType.MechanicalFailure, Severity.Critical, "Engine malfunction", TimeSpan.FromMinutes(45));
            await Task.Delay(300);
            await deliveryService.ReachCheckpointAsync(delivery3Id, route3.Checkpoints[0]);
            // Delivery not completed - in progress

            var summary3 = await GetDeliverySummary(repository, summaryBuilder, delivery3Id.ToString());
            PrintDeliverySummary("Delivery #3", summary3);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Error in Delivery #3: {ex.Message}");
        }

        // Concurrent delivery demonstration
        await DemonstrateConcurrentDeliveryScenario();

        // Fleet management demonstration
        await DemonstrateFleetManagementCapabilities(deliveryService, driverRepository);

        Console.WriteLine("\nSpace Delivery Race Simulation Complete!");
        
        // Show final metrics
        metricsHandler.PrintSummary();
    }

    private static async Task SeedMasterDataAsync(IDriverRepository driverRepository, IVehicleRepository vehicleRepository, IRouteRepository routeRepository)
    {
        // Add drivers
        var driver1 = DemoDataFactory.CreateDriverJohn();
        var driver2 = new Driver(Guid.NewGuid(), "Sarah Starlight");
        await driverRepository.AddAsync(driver1);
        await driverRepository.AddAsync(driver2);
        
        // Add vehicles
        var vehicle1 = DemoDataFactory.CreateRocketVanVehicle();
        var vehicle2 = new Vehicle(Guid.NewGuid(), "Cosmic Hauler", VehicleType.HoverTruck());
        await vehicleRepository.AddAsync(vehicle1);
        await vehicleRepository.AddAsync(vehicle2);
        
        // Add routes
        var route1 = DemoDataFactory.CreateRouteEarthToMars();
        var route2 = DemoDataFactory.CreateRouteMarsToEuropa();
        await routeRepository.AddAsync(route1);
        await routeRepository.AddAsync(route2);
        
        Console.WriteLine("[OK] Master data seeded successfully");
    }

    private static async Task<DeliverySummary> GetDeliverySummary(
        IDeliveryRepository repository, 
        DeliverySummaryBuilder summaryBuilder, 
        string deliveryId)
    {
        var events = await repository.GetEventsAsync(Guid.Parse(deliveryId));
        return summaryBuilder.BuildFromEvents(deliveryId, events);
    }

    private static void PrintDeliverySummary(string title, DeliverySummary summary)
    {
        Console.WriteLine($"\n{title} Summary:");
        Console.WriteLine($"   Status: {summary.FinalStatus}");
        Console.WriteLine($"   Duration: {FormatDuration(summary.TotalDuration)}");
        Console.WriteLine($"   Checkpoints: {summary.CheckpointsReached}");
        Console.WriteLine($"   Incidents: {summary.IncidentsCount}");
        
        if (summary.IncidentsCount > 0)
        {
            Console.WriteLine($"   Total Delay: {FormatDuration(summary.TotalDelay)}");
            
            foreach (var (type, count) in summary.IncidentsByType)
            {
                Console.WriteLine($"   - {type}: {count}");
            }
            
            foreach (var (severity, count) in summary.IncidentsBySeverity)
            {
                Console.WriteLine($"   - {severity}: {count}");
            }
        }
        
        if (summary.FinalStatus == DeliveryStatus.Completed)
            {
            Console.WriteLine($"   Completed: {summary.CompletedAt:yyyy-MM-dd HH:mm:ss}");
        }
    }

    private static string FormatDuration(TimeSpan duration)
    {
        if (duration == TimeSpan.Zero)
            return "0h 0m 0s";
            
        var hours = (int)duration.TotalHours;
        var minutes = duration.Minutes;
        var seconds = duration.Seconds;
        
        if (hours > 0)
        {
            minutes -= hours * 60;
        }
            
        if (hours > 0 || minutes > 0)
            return $"{hours}h {minutes}m {seconds}s";
        else if (seconds > 0)
            return $"{seconds}.{duration.Milliseconds:D3}s"; // Show milliseconds for short durations
        else
            return $"{duration.Milliseconds}ms"; // Show milliseconds only for very short durations
    }

    private static async Task DemonstrateConcurrentDeliveryScenario()
    {
        Console.WriteLine("\n=== CONCURRENT DELIVERY SCENARIO ===");
        Console.WriteLine("Demonstrating optimistic concurrency with competing operations...\n");

        // Setup services for concurrency demo
        var (deliveryService, summaryBuilder, repository, eventDispatcher, driverRepository, vehicleRepository, routeRepository, _) = BuildServices();
        
        // Seed data for concurrency demo
        await SeedMasterDataAsync(driverRepository, vehicleRepository, routeRepository);
        
        // Get existing data from repositories
        var concurrencyDrivers = await driverRepository.GetAllAsync();
        var concurrencyVehicles = await vehicleRepository.GetAllAsync();
        var concurrencyRoutes = await routeRepository.GetAllAsync();
        
        var driver = concurrencyDrivers.First();
        var vehicle = concurrencyVehicles.First();
        var route = concurrencyRoutes.First();

        var deliveryId = Guid.NewGuid();
        
        try
        {
            // Create and start delivery (has at least 1 persisted event)
            await deliveryService.CreateDeliveryAsync(deliveryId, driver.Id, vehicle.Id, route.Id);
            await deliveryService.StartDeliveryAsync(deliveryId);
            
            // Get current version after successful operations
            var delivery = await repository.GetByIdAsync(deliveryId);
            var staleVersion = delivery.Version;
            
            Console.WriteLine($"Delivery started with version {staleVersion}");
            Console.WriteLine("Performing one successful operation to bump version...");
            
            // Perform one successful operation to bump version
            await deliveryService.ReachCheckpointAsync(deliveryId, route.Checkpoints[0]);
            
            var bumpedDelivery = await repository.GetByIdAsync(deliveryId);
            Console.WriteLine($"Version bumped to: {bumpedDelivery.Version}");
            Console.WriteLine($"Now attempting two concurrent operations with stale version {staleVersion}...\n");

            // Create two tasks that try to record incidents with the stale version
            var task1 = TryRecordIncidentWithStaleVersion(
                deliveryService, repository, deliveryId, staleVersion,
                IncidentType.AsteroidField, Severity.High, "Task 1: Asteroid field detected", TimeSpan.FromMinutes(15));
                
            var task2 = TryRecordIncidentWithStaleVersion(
                deliveryService, repository, deliveryId, staleVersion,
                IncidentType.CosmicStorm, Severity.Medium, "Task 2: Cosmic storm warning", TimeSpan.FromMinutes(10));

            // Run both tasks concurrently
            var results = await Task.WhenAll(task1, task2);
            
            Console.WriteLine("\nResults:");
            Console.WriteLine($"   Task 1 (Asteroid): {(results[0].Success ? "[OK] SUCCESS" : "[FAILED] FAILED")} - {results[0].Message}");
            Console.WriteLine($"   Task 2 (CosmicStorm): {(results[1].Success ? "[OK] SUCCESS" : "[FAILED] FAILED")} - {results[1].Message}");
            
            // Show final delivery state
            var finalDelivery = await repository.GetByIdAsync(deliveryId);
            Console.WriteLine($"\nFinal delivery version: {finalDelivery.Version}");
            Console.WriteLine("Concurrency demo complete - optimistic concurrency enforced!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Concurrency demo error: {ex.Message}");
        }
    }

    private static async Task<(bool Success, string Message)> TryRecordIncidentWithStaleVersion(
        DeliveryService deliveryService,
        IDeliveryRepository repository,
        Guid deliveryId, 
        long staleVersion,
        IncidentType incidentType, 
        Severity severity, 
        string notes, 
        TimeSpan delay)
    {
        try
        {
            // Load delivery and explicitly use stale version to force concurrency conflict
            var delivery = await repository.GetByIdAsync(deliveryId);
            delivery.RecordIncident(incidentType, severity, notes, delay);
            await repository.SaveAsync(delivery, staleVersion); // Use stale version
            return (true, $"Incident recorded successfully");
        }
        catch (ConcurrencyException ex)
        {
            return (false, $"Concurrency conflict: Expected v{ex.ExpectedVersion}, found v{ex.ActualVersion}");
        }
        catch (Exception ex)
        {
            return (false, $"Unexpected error: {ex.Message}");
        }
    }

    private static async Task DemonstrateFleetManagementCapabilities(
        DeliveryService deliveryService, 
        IDriverRepository driverRepository)
    {
        Console.WriteLine("\n=== FLEET MANAGEMENT DASHBOARD ===");
        Console.WriteLine("Demonstrating fleet-wide query capabilities...\n");

        try
        {
            // Get all deliveries in the fleet
            var allDeliveries = await deliveryService.GetAllDeliveriesAsync();
            Console.WriteLine($"📊 Total deliveries in fleet: {allDeliveries.Count}");

            // Show deliveries by status
            var activeDeliveries = await deliveryService.GetActiveDeliveriesAsync();
            var notStartedDeliveries = await deliveryService.GetNotStartedDeliveriesAsync();
            var completedDeliveries = await deliveryService.GetCompletedDeliveriesAsync();

            Console.WriteLine($"🚀 Active deliveries: {activeDeliveries.Count}");
            Console.WriteLine($"⏳ Not started deliveries: {notStartedDeliveries.Count}");
            Console.WriteLine($"✅ Completed deliveries: {completedDeliveries.Count}");

            // Show breakdown by status
            Console.WriteLine("\n📈 Fleet Status Breakdown:");
            foreach (DeliveryStatus status in Enum.GetValues(typeof(DeliveryStatus)))
            {
                var deliveriesByStatus = await deliveryService.GetDeliveriesByStatusAsync(status);
                Console.WriteLine($"   {status}: {deliveriesByStatus.Count}");
            }

            // Show deliveries per driver
            Console.WriteLine("\n👨‍🚀 Deliveries by Driver:");
            var drivers = await driverRepository.GetAllAsync();
            foreach (var driver in drivers)
            {
                var driverDeliveries = await deliveryService.GetDeliveriesByDriverAsync(driver.Id);
                Console.WriteLine($"   {driver.Name}: {driverDeliveries.Count} deliveries");
                
                // Show status breakdown for each driver
                if (driverDeliveries.Count > 0)
                {
                    var statusCounts = driverDeliveries
                        .GroupBy(d => d.Status)
                        .ToDictionary(g => g.Key, g => g.Count());
                    
                    foreach (var kvp in statusCounts)
                    {
                        Console.WriteLine($"     - {kvp.Key}: {kvp.Value}");
                    }
                }
            }

            // Show details of active deliveries
            if (activeDeliveries.Count > 0)
            {
                Console.WriteLine("\n🚚 Active Delivery Details:");
                foreach (var delivery in activeDeliveries)
                {
                    var driver = await driverRepository.GetByIdAsync(delivery.DriverId);
                    Console.WriteLine($"   Delivery {delivery.Id:N}: Driver {driver?.Name ?? "Unknown"}, Status: {delivery.Status}");
                }
            }

            Console.WriteLine("\n✅ Fleet management dashboard demonstration complete!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Fleet management demo error: {ex.Message}");
        }
    }
}