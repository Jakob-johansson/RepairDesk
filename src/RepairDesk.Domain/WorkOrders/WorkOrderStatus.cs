namespace RepairDesk.Domain.WorkOrders;

public enum WorkOrderStatus
{
    Received,
    Diagnosing,
    WaitingForParts,
    InRepair,
    Done,
    PickedUp,
    Cancelled
}