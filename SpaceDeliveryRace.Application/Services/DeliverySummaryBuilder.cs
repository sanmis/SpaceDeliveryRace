using SpaceDeliveryRace.Domain.Enums;
using SpaceDeliveryRace.Domain.Events;
using SpaceDeliveryRace.Application.ReadModels;

namespace SpaceDeliveryRace.Application.Services
{
    public class DeliverySummaryBuilder
    {
        public DeliverySummary BuildFromEvents(string deliveryId, IEnumerable<IDomainEvent> events)
        {
            var eventList = events.OrderBy(e => e.SequenceNumber).ToList();
            var summary = new DeliverySummary { DeliveryId = Guid.Parse(deliveryId) };

            DateTime? startedAt = null;
            DateTime? completedAt = null;
            TimeSpan? actualDuration = null;

            foreach (var @event in eventList)
            {
                switch (@event)
                {
                    case DeliveryStarted started:
                        startedAt = started.Timestamp;
                        break;

                    case CheckpointReached checkpoint:
                        summary.CheckpointsReached++;
                        break;

                    case IncidentOccurred incident:
                        summary.IncidentsCount++;
                        summary.TotalDelay = summary.TotalDelay.Add(incident.Delay ?? TimeSpan.Zero);
                        
                        // Group by type
                        if (summary.IncidentsByType.ContainsKey(incident.Type))
                            summary.IncidentsByType[incident.Type]++;
                        else
                            summary.IncidentsByType[incident.Type] = 1;

                        // Group by severity
                        if (summary.IncidentsBySeverity.ContainsKey(incident.Severity))
                            summary.IncidentsBySeverity[incident.Severity]++;
                        else
                            summary.IncidentsBySeverity[incident.Severity] = 1;
                        break;

                    case DeliveryCompleted completed:
                        completedAt = completed.Timestamp;
                        actualDuration = completed.Duration;
                        break;
                }
            }

            // Calculate final status
            if (completedAt.HasValue)
            {
                summary.FinalStatus = DeliveryStatus.Completed;
                summary.CompletedAt = completedAt.Value;
                // Use the actual duration from the event, or calculate as fallback
                summary.TotalDuration = actualDuration ?? 
                    (startedAt.HasValue ? completedAt.Value - startedAt.Value : TimeSpan.Zero);
            }
            else if (startedAt.HasValue)
            {
                summary.FinalStatus = DeliveryStatus.InProgress;
                summary.TotalDuration = DateTime.UtcNow - startedAt.Value;
            }
            else
            {
                summary.FinalStatus = DeliveryStatus.NotStarted;
                summary.TotalDuration = TimeSpan.Zero;
            }

            return summary;
        }
    }
}