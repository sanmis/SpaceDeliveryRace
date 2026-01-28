using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Domain.Enums;

namespace SpaceDeliveryRace.Application.EventHandlers
{
    public class DeliveryMetricsHandler : IEventHandler<IncidentOccurred>
    {
        private int _totalIncidents = 0;
        private readonly Dictionary<IncidentType, int> _incidentsByType = new();
        private readonly Dictionary<Severity, int> _incidentsBySeverity = new();

        public Task HandleAsync(IncidentOccurred evt)
        {
            _totalIncidents++;
            
            // Count by type
            if (_incidentsByType.ContainsKey(evt.Type))
                _incidentsByType[evt.Type]++;
            else
                _incidentsByType[evt.Type] = 1;

            // Count by severity
            if (_incidentsBySeverity.ContainsKey(evt.Severity))
                _incidentsBySeverity[evt.Severity]++;
            else
                _incidentsBySeverity[evt.Severity] = 1;

            Console.WriteLine($"[METRICS] Total incidents: {_totalIncidents}");
            
            if (evt.Delay.HasValue)
                Console.WriteLine($"[METRICS] Total delay from this incident: {evt.Delay.Value.TotalMinutes:F0} minutes");

            return Task.CompletedTask;
        }

        public void PrintSummary()
        {
            Console.WriteLine("\n[METRICS SUMMARY]");
            Console.WriteLine($"   Total Incidents: {_totalIncidents}");
            
            if (_incidentsByType.Any())
            {
                Console.WriteLine("   By Type:");
                foreach (var (type, count) in _incidentsByType)
                    Console.WriteLine($"     - {type}: {count}");
            }
            
            if (_incidentsBySeverity.Any())
            {
                Console.WriteLine("   By Severity:");
                foreach (var (severity, count) in _incidentsBySeverity)
                    Console.WriteLine($"     - {severity}: {count}");
            }
        }
    }
}