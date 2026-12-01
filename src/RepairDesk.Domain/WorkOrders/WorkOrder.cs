namespace RepairDesk.Domain.WorkOrders;

public class WorkOrder
{
    public WorkOrderStatus Status { get; private set; } = WorkOrderStatus.Recieved;
    
    public void ChangeStatus(WorkOrderStatus newStatus)
    {
        Status = newStatus;
    }


}

