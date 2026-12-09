using RepairDesk.Domain.Customers;
using RepairDesk.Domain.Devices;
using RepairDesk.Domain.Inventory;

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
    private readonly List<WorkOrderPart> _parts = [];
    public IReadOnlyList<WorkOrderPart> Parts => _parts;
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

    public void AddPart(SparePart part, int quantity)
    {
        ArgumentNullException.ThrowIfNull(part);


        if (Status == WorkOrderStatus.Done || Status == WorkOrderStatus.PickedUp)
        {
            throw new InvalidOperationException(
                $"Cannot add {part.Name} to a work order that is {Status}");
        }

        part.Reserve(quantity);

        var line = _parts.FirstOrDefault(p => p.Part == part);
        if (line is null)
        {
            _parts.Add(new WorkOrderPart(part, quantity));
        }
        else
        {
            line.Increase(quantity);
        }
    }



}