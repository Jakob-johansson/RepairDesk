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

}