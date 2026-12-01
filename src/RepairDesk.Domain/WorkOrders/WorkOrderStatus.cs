namespace RepairDesk.Domain.WorkOrders;

public enum WorkOrderStatus
{
    Recieved,
    Diagnosing, 
    WaitingForParts,
    InRepair,
    Done,
    PickedUp
}