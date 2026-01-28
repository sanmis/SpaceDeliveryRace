using SpaceDeliveryRace.Application.Interfaces;
using SpaceDeliveryRace.Domain.Events;

namespace SpaceDeliveryRace.Application.EventHandlers
{
    public class DeliveryEventLogger : 
        IEventHandler<DeliveryStarted>,
        IEventHandler<CheckpointReached>,
        IEventHandler<IncidentOccurred>,
        IEventHandler<DeliveryCompleted>
    {
        public Task HandleAsync(DeliveryStarted evt)
        {
            Console.WriteLine($"[LOG] Delivery {evt.DeliveryId} started at {evt.Timestamp:yyyy-MM-dd HH:mm:ss}");
            return Task.CompletedTask;
        }

        public Task HandleAsync(CheckpointReached evt)
        {
            Console.WriteLine($"[LOG] Delivery {evt.DeliveryId} reached checkpoint {evt.Checkpoint.SequenceNumber} at {evt.Timestamp:yyyy-MM-dd HH:mm:ss}");
            return Task.CompletedTask;
        }

        public Task HandleAsync(IncidentOccurred evt)
        {
            Console.WriteLine($"[LOG] Delivery {evt.DeliveryId} incident: {evt.Type} ({evt.Severity}) at {evt.Timestamp:yyyy-MM-dd HH:mm:ss} - {evt.Notes}");
            return Task.CompletedTask;
        }

        public Task HandleAsync(DeliveryCompleted evt)
        {
            Console.WriteLine($"[LOG] Delivery {evt.DeliveryId} completed at {evt.Timestamp:yyyy-MM-dd HH:mm:ss} in {evt.Duration}");
            return Task.CompletedTask;
        }
    }
}