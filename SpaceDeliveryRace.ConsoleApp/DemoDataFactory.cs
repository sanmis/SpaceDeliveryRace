using SpaceDeliveryRace.Domain.Models;
using SpaceDeliveryRace.Domain.ValueObjects;

namespace SpaceDeliveryRace.ConsoleApp
{
    public static class DemoDataFactory
    {
        public static (Driver driver, Vehicle vehicle, Route route) CreateEarthToMarsScenario()
        {
            var driver = CreateDriverJohn();
            var vehicle = CreateRocketVanVehicle();
            var route = CreateRouteEarthToMars();
            return (driver, vehicle, route);
        }

        public static Driver CreateDriverJohn()
        {
            return new Driver(Guid.NewGuid(), "John Spacewalker");
        }

        public static Vehicle CreateRocketVanVehicle()
        {
            return new Vehicle(Guid.NewGuid(), "Starship Express", VehicleType.RocketVan());
        }

        public static Route CreateRouteEarthToMars()
        {
            return new Route(
                Guid.NewGuid(),
                "Earth to Mars Route",
                new Location("Earth Station", 0, 0, 0),
                new Location("Mars Station", 100.5, 200.3, 50.7),
                new List<Checkpoint>
                {
                    new Checkpoint(new Location("Luna Station", 50.2, 100.1, 25.3), 1),
                    new Checkpoint(new Location("Orbit Transfer Point", 75.8, 150.2, 37.9), 2),
                    new Checkpoint(new Location("Mars Approach", 90.1, 175.4, 45.2), 3)
                });
        }

        public static Route CreateRouteMarsToEuropa()
        {
            return new Route(
                Guid.NewGuid(),
                "Mars to Europa Route",
                new Location("Mars Station", 0, 0, 0),
                new Location("Europa Station", 150.8, 300.2, 75.4),
                new List<Checkpoint>
                {
                    new Checkpoint(new Location("Phobos Transfer", 75.4, 150.1, 37.7), 1),
                    new Checkpoint(new Location("Asteroid Belt Crossing", 112.6, 225.3, 56.5), 2),
                    new Checkpoint(new Location("Europa Approach", 135.2, 270.1, 67.9), 3)
                });
        }

        public static Route CreateRouteMarsStationToPhobos()
        {
            return new Route(
                Guid.NewGuid(),
                "Mars Station to Phobos Route",
                new Location("Mars Station", 0, 0, 0),
                new Location("Phobos Station", 25.3, 50.7, 12.6),
                new List<Checkpoint>
                {
                    new Checkpoint(new Location("Mars Orbit", 12.6, 25.3, 6.3), 1)
                });
        }
    }
}