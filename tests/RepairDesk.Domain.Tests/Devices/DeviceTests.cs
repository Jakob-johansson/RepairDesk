using RepairDesk.Domain.Devices;
using Xunit;

namespace RepairDesk.Domain.Tests.Devices;

public class DeviceTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var device = new Device("Apple", "iPhone 13", "356938035643809");

        Assert.Equal("Apple", device.Brand);
        Assert.Equal("iPhone 13", device.Model);
        Assert.Equal("356938035643809", device.Imei);
    }

    [Fact]
    public void Create_WithoutImei_IsAllowed()
    {
        var device = new Device("Samsung", "Galaxy S23");

        Assert.Null(device.Imei);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingBrand_Throws(string? brand)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Device(brand!, "iPhone 13"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingModel_Throws(string? model)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Device("Apple", model!));
    }
}