using RepairDesk.Domain.WorkOrders;
using Xunit;

namespace RepairDesk.Domain.Tests.WorkOrders;

public class WorkOrderTests
{
    // Create workorder

    [Fact]
    public void NewWorkOrder_HasStatusReceived()
    {
        var workOrder = TestData.WorkOrder();

        Assert.Equal(WorkOrderStatus.Received, workOrder.Status);
    }

    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var customer = TestData.Customer();
        var device = TestData.Device();

        var workOrder = new WorkOrder(customer, device, "Cracked screen");

        Assert.Same(customer, workOrder.Customer);
        Assert.Same(device, workOrder.Device);
        Assert.Equal("Cracked screen", workOrder.ProblemDescription);
    }

    [Fact]
    public void Create_WithoutCustomer_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => new WorkOrder(null!, TestData.Device(), "Cracked screen"));
    }

    [Fact]
    public void Create_WithoutDevice_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => new WorkOrder(TestData.Customer(), null!, "Cracked screen"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingProblemDescription_Throws(string? description)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new WorkOrder(TestData.Customer(), TestData.Device(), description!));
    }

    // Status flow

    [Theory]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.Diagnosing)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.WaitingForParts)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.WaitingForParts, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.WaitingForParts)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.Done)]
    [InlineData(WorkOrderStatus.Done, WorkOrderStatus.PickedUp)]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.WaitingForParts, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.PickedUp)]
    public void ChangeStatus_AllowedTransition_UpdatesStatus(
        WorkOrderStatus from, WorkOrderStatus to)
    {
        var workOrder = CreateWorkOrderWithStatus(from);

        workOrder.ChangeStatus(to);

        Assert.Equal(to, workOrder.Status);
    }

    [Theory]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.PickedUp)]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.Received)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.Received)]
    [InlineData(WorkOrderStatus.WaitingForParts, WorkOrderStatus.Done)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.PickedUp)]
    [InlineData(WorkOrderStatus.Done, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.PickedUp, WorkOrderStatus.Received)]
    [InlineData(WorkOrderStatus.PickedUp, WorkOrderStatus.Diagnosing)]
    [InlineData(WorkOrderStatus.Done, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.PickedUp, WorkOrderStatus.Cancelled)]
    [InlineData(WorkOrderStatus.Cancelled, WorkOrderStatus.InRepair)]
    public void ChangeStatus_InvalidTransition_ThrowsAndKeepsStatus(
        WorkOrderStatus from, WorkOrderStatus to)
    {
        var workOrder = CreateWorkOrderWithStatus(from);

        Assert.Throws<InvalidOperationException>(() => workOrder.ChangeStatus(to));
        Assert.Equal(from, workOrder.Status);
    }

    // Add parts

    [Fact]
    public void AddPart_ReservesPartAndAddsLine()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);

        workOrder.AddPart(part, 2);

        var line = Assert.Single(workOrder.Parts);
        Assert.Same(part, line.Part);
        Assert.Equal(2, line.Quantity);
        Assert.Equal(2, part.ReservedQuantity);
    }

    [Fact]
    public void AddPart_SamePartTwice_IncreasesQuantityOnSameLine()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);

        workOrder.AddPart(part, 1);
        workOrder.AddPart(part, 2);

        var line = Assert.Single(workOrder.Parts);
        Assert.Equal(3, line.Quantity);
        Assert.Equal(3, part.ReservedQuantity);
    }

    [Fact]
    public void AddPart_NotEnoughInStock_ThrowsAndAddsNothing()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 1);

        Assert.Throws<InvalidOperationException>(() => workOrder.AddPart(part, 2));
        Assert.Empty(workOrder.Parts);
        Assert.Equal(0, part.ReservedQuantity);
    }

    [Fact]
    public void AddPart_WithoutPart_Throws()
    {
        var workOrder = TestData.WorkOrder();

        Assert.Throws<ArgumentNullException>(() => workOrder.AddPart(null!, 1));
    }

    [Theory]
    [InlineData(WorkOrderStatus.Done)]
    [InlineData(WorkOrderStatus.PickedUp)]
    [InlineData(WorkOrderStatus.Cancelled)]
    public void AddPart_WhenRepairIsFinished_Throws(WorkOrderStatus status)
    {
        var workOrder = CreateWorkOrderWithStatus(status);
        var part = TestData.SparePart();

        Assert.Throws<InvalidOperationException>(() => workOrder.AddPart(part, 1));
    }

    // Remove parts

    [Fact]
    public void RemovePart_ReleasesPartAndReducesLine()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);
        workOrder.AddPart(part, 3);

        workOrder.RemovePart(part, 1);

        var line = Assert.Single(workOrder.Parts);
        Assert.Equal(2, line.Quantity);
        Assert.Equal(2, part.ReservedQuantity);
    }

    [Fact]
    public void RemovePart_AllOfPart_RemovesLine()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);
        workOrder.AddPart(part, 2);

        workOrder.RemovePart(part, 2);

        Assert.Empty(workOrder.Parts);
        Assert.Equal(0, part.ReservedQuantity);
    }

    [Fact]
    public void RemovePart_NotOnWorkOrder_Throws()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart();

        Assert.Throws<InvalidOperationException>(() => workOrder.RemovePart(part, 1));
    }

    [Fact]
    public void RemovePart_MoreThanOnWorkOrder_ThrowsAndKeepsState()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);
        workOrder.AddPart(part, 2);

        Assert.Throws<InvalidOperationException>(() => workOrder.RemovePart(part, 3));
        Assert.Equal(2, Assert.Single(workOrder.Parts).Quantity);
        Assert.Equal(2, part.ReservedQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RemovePart_WithZeroOrNegative_Throws(int quantity)
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart();
        workOrder.AddPart(part, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => workOrder.RemovePart(part, quantity));
    }

    [Fact]
    public void RemovePart_WithoutPart_Throws()
    {
        var workOrder = TestData.WorkOrder();

        Assert.Throws<ArgumentNullException>(() => workOrder.RemovePart(null!, 1));
    }

    [Theory]
    [InlineData(WorkOrderStatus.Done)]
    [InlineData(WorkOrderStatus.PickedUp)]
    [InlineData(WorkOrderStatus.Cancelled)]
    public void RemovePart_WhenRepairIsFinished_Throws(WorkOrderStatus status)
    {
        var workOrder = CreateWorkOrderWithStatus(status);
        var part = TestData.SparePart();

        Assert.Throws<InvalidOperationException>(() => workOrder.RemovePart(part, 1));
    }

    // Done and Cancelled

    [Fact]
    public void ChangeStatus_ToDone_ConsumesAllParts()
    {
        var workOrder = TestData.WorkOrder();
        var screen = TestData.SparePart(stock: 5, name: "iPhone 13 screen");
        var battery = TestData.SparePart(stock: 3, name: "iPhone 13 battery");
        workOrder.AddPart(screen, 2);
        workOrder.AddPart(battery, 1);
        workOrder.ChangeStatus(WorkOrderStatus.Diagnosing);
        workOrder.ChangeStatus(WorkOrderStatus.InRepair);

        workOrder.ChangeStatus(WorkOrderStatus.Done);

        Assert.Equal(3, screen.QuantityInStock);
        Assert.Equal(0, screen.ReservedQuantity);
        Assert.Equal(2, battery.QuantityInStock);
        Assert.Equal(0, battery.ReservedQuantity);
    }

    [Fact]
    public void ChangeStatus_ToDone_KeepsPartLinesAsHistory()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart();
        workOrder.AddPart(part, 2);
        workOrder.ChangeStatus(WorkOrderStatus.Diagnosing);
        workOrder.ChangeStatus(WorkOrderStatus.InRepair);

        workOrder.ChangeStatus(WorkOrderStatus.Done);

        Assert.Equal(2, Assert.Single(workOrder.Parts).Quantity);
    }

    [Fact]
    public void ChangeStatus_BeforeDone_DoesNotConsumeParts()
    {
        var workOrder = TestData.WorkOrder();
        var part = TestData.SparePart(stock: 5);
        workOrder.AddPart(part, 2);

        workOrder.ChangeStatus(WorkOrderStatus.Diagnosing);
        workOrder.ChangeStatus(WorkOrderStatus.InRepair);

        Assert.Equal(5, part.QuantityInStock);
        Assert.Equal(2, part.ReservedQuantity);
    }

    [Fact]
    public void ChangeStatus_ToCancelled_ReleasesAllPartsAndClearsLines()
    {
        var workOrder = TestData.WorkOrder();
        var screen = TestData.SparePart(stock: 5, name: "iPhone 13 screen");
        var battery = TestData.SparePart(stock: 3, name: "iPhone 13 battery");
        workOrder.AddPart(screen, 2);
        workOrder.AddPart(battery, 1);

        workOrder.ChangeStatus(WorkOrderStatus.Cancelled);

        Assert.Empty(workOrder.Parts);
        Assert.Equal(0, screen.ReservedQuantity);
        Assert.Equal(5, screen.QuantityInStock);
        Assert.Equal(0, battery.ReservedQuantity);
        Assert.Equal(3, battery.QuantityInStock);
    }

    //  Help methods

    private static WorkOrder CreateWorkOrderWithStatus(WorkOrderStatus status)
    {
        WorkOrderStatus[] path = status switch
        {
            WorkOrderStatus.Received => [],
            WorkOrderStatus.Diagnosing => [WorkOrderStatus.Diagnosing],
            WorkOrderStatus.WaitingForParts => [WorkOrderStatus.Diagnosing, WorkOrderStatus.WaitingForParts],
            WorkOrderStatus.InRepair => [WorkOrderStatus.Diagnosing, WorkOrderStatus.InRepair],
            WorkOrderStatus.Done => [WorkOrderStatus.Diagnosing, WorkOrderStatus.InRepair, WorkOrderStatus.Done],
            WorkOrderStatus.PickedUp => [WorkOrderStatus.Diagnosing, WorkOrderStatus.InRepair, WorkOrderStatus.Done, WorkOrderStatus.PickedUp],
            WorkOrderStatus.Cancelled => [WorkOrderStatus.Cancelled],
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };

        var workOrder = TestData.WorkOrder();
        foreach (var step in path)
        {
            workOrder.ChangeStatus(step);
        }
        return workOrder;
    }
}