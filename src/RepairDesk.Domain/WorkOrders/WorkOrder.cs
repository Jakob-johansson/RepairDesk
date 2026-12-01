namespace RepairDesk.Domain.WorkOrders;

public class WorkOrder
{
    private static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions = new()
    {
        [WorkOrderStatus.Received]        = [WorkOrderStatus.Diagnosing],
        [WorkOrderStatus.Diagnosing]      = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.InRepair],
        [WorkOrderStatus.WaitingForParts] = [WorkOrderStatus.InRepair],
        [WorkOrderStatus.InRepair]        = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.Done],
        [WorkOrderStatus.Done]            = [WorkOrderStatus.PickedUp],
        [WorkOrderStatus.PickedUp]        = []
    };

    public WorkOrderStatus Status { get; private set; } = WorkOrderStatus.Received;

    public void ChangeStatus(WorkOrderStatus newStatus)
    {
        if (!AllowedTransitions[Status].Contains(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change status from {Status} to {newStatus}.");
        }

        Status = newStatus;
    }
}