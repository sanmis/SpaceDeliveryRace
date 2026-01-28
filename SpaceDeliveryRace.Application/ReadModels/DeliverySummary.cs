using SpaceDeliveryRace.Domain.Enums;

namespace SpaceDeliveryRace.Application.ReadModels
{
    public class DeliverySummary
    {
        public Guid DeliveryId { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public int CheckpointsReached { get; set; }
        public int IncidentsCount { get; set; }
        public TimeSpan TotalDelay { get; set; }
        public Dictionary<IncidentType, int> IncidentsByType { get; set; } = new();
        public Dictionary<Severity, int> IncidentsBySeverity { get; set; } = new();
        public DeliveryStatus FinalStatus { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}