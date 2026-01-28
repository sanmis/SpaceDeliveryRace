using SpaceDeliveryRace.Domain.Enums;

namespace SpaceDeliveryRace.Domain.ValueObjects;

/// <summary>
/// Immutable snapshot of delivery state for repository persistence
/// </summary>
public record DeliverySnapshot(
    Guid Id,
    Guid DriverId,
    Guid VehicleId,
    Guid RouteId,
    DeliveryStatus Status,
    long Version,
    DateTime? StartedAt
);