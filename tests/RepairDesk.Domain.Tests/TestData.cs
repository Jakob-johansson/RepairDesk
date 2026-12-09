using RepairDesk.Domain.Customers;
using RepairDesk.Domain.Devices;
using RepairDesk.Domain.Inventory;
using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Domain.Tests;

internal static class TestData
{
    public static Customer Customer() => new("Destiny Eriksson", "0701234567");
    public static Device Device() => new("Samsung", "s26 Ultra");
    public static WorkOrder WorkOrder() => new(Customer(), Device(), "Cracked screen");

    public static SparePart SparePart(int stock = 5, string name = "iPhone 13 screen")
    {
        var part = new SparePart(name);
        part.Restock(stock);
        return part;
    }
}