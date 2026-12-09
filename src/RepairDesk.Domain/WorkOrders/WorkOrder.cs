using RepairDesk.Domain.Customers;
using RepairDesk.Domain.Devices;

namespace RepairDesk.Domain.WorkOrders;

public class WorkOrder
{
    private static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions = new()
    {
        [WorkOrderStatus.Received] = [WorkOrderStatus.Diagnosing],
        [WorkOrderStatus.Diagnosing] = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.InRepair],
        [WorkOrderStatus.WaitingForParts] = [WorkOrderStatus.InRepair],
        [WorkOrderStatus.InRepair] = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.Done],
        [WorkOrderStatus.Done] = [WorkOrderStatus.PickedUp],
        [WorkOrderStatus.PickedUp] = []
    };
    public Guid id { get; } = Guid.NewGuid();
    public Customer Customer { get; }
    public Device Device { get; }
    public string ProblemDescription { get; }
    public WorkOrderStatus Status { get; private set; } = WorkOrderStatus.Received;
    public WorkOrder(Customer customer, Device device, string problemDescription)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(device);
        ArgumentException.ThrowIfNullOrWhiteSpace(problemDescription);

        Customer = customer;
        Device = device;
        ProblemDescription = problemDescription.Trim();


    }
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