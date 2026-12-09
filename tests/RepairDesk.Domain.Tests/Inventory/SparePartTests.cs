using RepairDesk.Domain.Inventory;
using Xunit;

namespace RepairDesk.Domain.Tests.Inventory;

public class SparePartTests
{

    [Fact]

    public void Create_WithValidData_StartsWithEmptyStock()
    {
        var part = new SparePart("Iphone 13 screen", minimumStock: 2);

        Assert.Equal("Iphone 13 screen", part.Name);
        Assert.Equal(2, part.MinimumStock);
        Assert.Equal(0, part.QuantityInStock);
        Assert.Equal(0, part.ReservedQuantity);
        Assert.Equal(0, part.Available);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingName_Throws(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => new SparePart(name!));
    }

    [Fact]
    public void Create_WithNegativeMinimumStock_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SparePart("Iphone 13 screen", minimumStock: -1));
    }
    [Fact]
    public void Restock_IncreasesQuantityInStock()
    {
        var part = new SparePart("Iphone 13 screen");
        part.Restock(5);
        part.Restock(3);

        Assert.Equal(8, part.QuantityInStock);
        Assert.Equal(8, part.Available);

    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Restock_WithZeroOrNegative_Throws(int quantity)
    {
        var part = new SparePart("iPhone 13 screen");

        Assert.Throws<ArgumentOutOfRangeException>(() => part.Restock(quantity));
    }

    private static SparePart CreatePartWithStock(int quantity)
    {
        var part = new SparePart("iPhone 13 screen");
        part.Restock(quantity);
        return part;
    }

    [Fact]
    public void Reserve_WithEnoughAvailable_ReservesWithoutChangingStock()
    {
        var part = CreatePartWithStock(5);

        part.Reserve(2);

        Assert.Equal(2, part.ReservedQuantity);
        Assert.Equal(3, part.Available);
        Assert.Equal(5, part.QuantityInStock);
    }

    [Fact]
    public void Reserve_MoreThanAvailable_ThrowsAndKeepsState()
    {
        var part = CreatePartWithStock(2);

        Assert.Throws<InvalidOperationException>(() => part.Reserve(3));
        Assert.Equal(0, part.ReservedQuantity);
    }

    [Fact]
    public void Reserve_AlreadyReservedPartsAreNotAvailable()
    {
        var part = CreatePartWithStock(3);
        part.Reserve(2);

        Assert.Throws<InvalidOperationException>(() => part.Reserve(2));
        Assert.Equal(2, part.ReservedQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Reserve_WithZeroOrNegative_Throws(int quantity)
    {
        var part = CreatePartWithStock(5);

        Assert.Throws<ArgumentOutOfRangeException>(() => part.Reserve(quantity));
    }

    [Fact]
    public void Release_ReducesReservedQuantity()
    {
        var part = CreatePartWithStock(5);
        part.Reserve(3);

        part.Release(2);

        Assert.Equal(1, part.ReservedQuantity);
        Assert.Equal(4, part.Available);
    }

    [Fact]
    public void Release_MoreThanReserved_ThrowsAndKeepsState()
    {
        var part = CreatePartWithStock(5);
        part.Reserve(1);

        Assert.Throws<InvalidOperationException>(() => part.Release(2));
        Assert.Equal(1, part.ReservedQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Release_WithZeroOrNegative_Throws(int quantity)
    {
        var part = CreatePartWithStock(5);
        part.Reserve(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => part.Release(quantity));
    }
    [Fact]
    public void Consume_ReservedParts_ReducesStockAndReserved()
    {
        var part = CreatePartWithStock(5);
        part.Reserve(3);

        part.Consume(2);

        Assert.Equal(3, part.QuantityInStock);
        Assert.Equal(1, part.ReservedQuantity);
        Assert.Equal(2, part.Available);
    }

    [Fact]
    public void Consume_MoreThanReserved_ThrowsAndKeepsState()
    {
        var part = CreatePartWithStock(5);
        part.Reserve(1);

        Assert.Throws<InvalidOperationException>(() => part.Consume(2));
        Assert.Equal(5, part.QuantityInStock);
        Assert.Equal(1, part.ReservedQuantity);
    }

    [Fact]
    public void Consume_WithoutReservation_Throws()
    {
        var part = CreatePartWithStock(5);

        Assert.Throws<InvalidOperationException>(() => part.Consume(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Consume_WithZeroOrNegative_Throws(int quantity)
    {
        var part = CreatePartWithStock(5);
        part.Reserve(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => part.Consume(quantity));
    }

    [Theory]
    [InlineData(1, 0, true)]
    [InlineData(2, 0, true)]
    [InlineData(3, 0, false)]
    [InlineData(5, 3, true)]
    public void IsLowStock_ComparesAvailableWithMinimum(int stock, int reserved, bool expected)
    {
        var part = new SparePart("iPhone 13 screen", minimumStock: 2);
        part.Restock(stock);
        if (reserved > 0)
        {
            part.Reserve(reserved);
        }

        Assert.Equal(expected, part.IsLowStock);
    }
    [Fact]
    public void WriteOff_ReducesStock()
    {
        var part = CreatePartWithStock(5);

        part.WriteOff(2, WriteOffReason.DeadOnArrival);

        Assert.Equal(3, part.QuantityInStock);
        Assert.Equal(3, part.Available);
    }

    [Fact]
    public void WriteOff_RecordsQuantityAndReason()
    {
        var part = CreatePartWithStock(5);

        part.WriteOff(2, WriteOffReason.DeadOnArrival);

        var writeOff = Assert.Single(part.WriteOffs);
        Assert.Equal(2, writeOff.Quantity);
        Assert.Equal(WriteOffReason.DeadOnArrival, writeOff.Reason);
    }

    [Fact]
    public void WriteOff_ReservedPartsCannotBeWrittenOff()
    {
        var part = CreatePartWithStock(3);
        part.Reserve(2);

        Assert.Throws<InvalidOperationException>(
            () => part.WriteOff(2, WriteOffReason.Lost));
        Assert.Equal(3, part.QuantityInStock);
        Assert.Empty(part.WriteOffs);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void WriteOff_WithZeroOrNegative_Throws(int quantity)
    {
        var part = CreatePartWithStock(5);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => part.WriteOff(quantity, WriteOffReason.Other));
    }
}