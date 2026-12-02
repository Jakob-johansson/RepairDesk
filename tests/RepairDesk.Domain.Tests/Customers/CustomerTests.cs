using RepairDesk.Domain.Customers;
using Xunit;

namespace RepairDesk.Domain.Tests.Customers;

public class CustomerTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var customer = new Customer("Jakob Johansson", "0701234567");

        Assert.Equal("Jakob Johansson", customer.Name);
        Assert.Equal("0701234567", customer.Phone);
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingName_Throws(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Customer(name!, "0701234567"));
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingPhone_Throws(string? phone)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Customer("Anna Svensson", phone!));
    }
}