using RepairDesk.Domain.Customers;
using RepairDesk.Domain.Devices;
using RepairDesk.Domain.Inventory;


namespace RepairDesk.Domain.WorkOrders;

public class WorkOrder
{
    private static readonly Dictionary<WorkOrderStatus, WorkOrderStatus[]> AllowedTransitions = new()
    {
        [WorkOrderStatus.Received] = [WorkOrderStatus.Diagnosing, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.Diagnosing] = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.InRepair, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.WaitingForParts] = [WorkOrderStatus.InRepair, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.InRepair] = [WorkOrderStatus.WaitingForParts, WorkOrderStatus.Done, WorkOrderStatus.Cancelled],
        [WorkOrderStatus.Done] = [WorkOrderStatus.PickedUp],
        [WorkOrderStatus.PickedUp] = [],
        [WorkOrderStatus.Cancelled] = [WorkOrderStatus.PickedUp]
    };

    public Guid Id { get; } = Guid.NewGuid();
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

        if (newStatus == WorkOrderStatus.Done)
        {
            ConsumeParts();
        }
        else if (newStatus == WorkOrderStatus.Cancelled)
        {
            ReleaseParts();
        }

        Status = newStatus;
    }

    public void AddPart(SparePart part, int quantity)
    {
        ArgumentNullException.ThrowIfNull(part);
        EnsurePartsCanBeChanged();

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

    public void RemovePart(SparePart part, int quantity)
    {
        ArgumentNullException.ThrowIfNull(part);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        EnsurePartsCanBeChanged();

        var line = _parts.FirstOrDefault(p => p.Part == part)
            ?? throw new InvalidOperationException(
                $"{part.Name} is not on this work order.");

        if (quantity > line.Quantity)
        {
            throw new InvalidOperationException(
                $"Cannot remove {quantity} of {part.Name}, only {line.Quantity} on this work order.");
        }

        part.Release(quantity);
        line.Decrease(quantity);

        if (line.Quantity == 0)
        {
            _parts.Remove(line);
        }
    }


    private void ConsumeParts()
    {
        foreach (var line in _parts)
        {
            line.Part.Consume(line.Quantity);
        }
    }

    private void ReleaseParts()
    {
        foreach (var line in _parts)
        {
            line.Part.Release(line.Quantity);
        }
        _parts.Clear();
    }
    private void EnsurePartsCanBeChanged()
    {
        if (Status is WorkOrderStatus.Done or WorkOrderStatus.PickedUp or WorkOrderStatus.Cancelled)
        {
            throw new InvalidOperationException(
                $"Parts cannot be changed on a work order that is {Status}.");
        }
    }
}