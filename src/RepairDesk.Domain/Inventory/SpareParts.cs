namespace RepairDesk.Domain.Inventory;

public class SparePart
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public int MinimumStock { get; }
    public int QuantityInStock { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int Available => QuantityInStock - ReservedQuantity;

    public SparePart(string name, int minimumStock = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStock);

        Name = name.Trim();
        MinimumStock = minimumStock;
    }

    public void Restock(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        QuantityInStock += quantity;
    }

}