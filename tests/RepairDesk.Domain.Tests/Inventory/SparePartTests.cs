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
}