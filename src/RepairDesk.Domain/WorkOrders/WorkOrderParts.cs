using RepairDesk.Domain.Inventory;

namespace RepairDesk.Domain.WorkOrders;

public class WorkOrderPart
{
    public SparePart Part { get; }
    public int Quantity { get; private set; }

    internal WorkOrderPart(SparePart part, int quantity)
    {
        Part = part;
        Quantity = quantity;
    }

    internal void Increase(int quantity) => Quantity += quantity;

    internal void Decrease(int quantity) => Quantity -= quantity;
}