
namespace RepairDesk.Domain.Inventory;

public class SparePart
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public int MinimumStock { get; }
    public int QuantityInStock { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int Available => QuantityInStock - ReservedQuantity;
    public bool IsLowStock => Available <= MinimumStock;
    private readonly List<StockWriteOff> _writeOffs = [];
    public IReadOnlyList<StockWriteOff> WriteOffs => _writeOffs;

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

    public void Reserve(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > Available)
        {
            throw new InvalidOperationException(
                     $"Cannot reserve {quantity} of {Name}, only {Available} available.");
        }

        ReservedQuantity += quantity;
    }

    public void Release(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > ReservedQuantity)
        {
            throw new InvalidOperationException(
                  $"Cannot release {quantity} of {Name}, only {ReservedQuantity} reserved.");
        }
        ReservedQuantity -= quantity;
    }

    public void Consume(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > ReservedQuantity)
        {
            throw new InvalidOperationException(
                $"Cannot consume {quantity} of {Name}, only {ReservedQuantity} reserved.");
        }
        ReservedQuantity -= quantity;
        QuantityInStock -= quantity;
    }

    public void WriteOff(int quantity, WriteOffReason reason)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > Available)
        {
            throw new InvalidOperationException(
                $"Cannot write off {quantity} of {Name}, only {Available} available.");
        }

        QuantityInStock -= quantity;
        _writeOffs.Add(new StockWriteOff(quantity, reason));
    }

}