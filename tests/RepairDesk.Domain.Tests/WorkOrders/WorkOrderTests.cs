using RepairDesk.Domain.Customers;
using RepairDesk.Domain.Devices;
using RepairDesk.Domain.WorkOrders;
using Xunit;

namespace RepairDesk.Domain.Tests.WorkOrders;

public class WorkOrderTests
{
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

    [Theory]
    [InlineData(WorkOrderStatus.Received, WorkOrderStatus.Diagnosing)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.WaitingForParts)]
    [InlineData(WorkOrderStatus.Diagnosing, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.WaitingForParts, WorkOrderStatus.InRepair)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.WaitingForParts)]
    [InlineData(WorkOrderStatus.InRepair, WorkOrderStatus.Done)]
    [InlineData(WorkOrderStatus.Done, WorkOrderStatus.PickedUp)]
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
    public void ChangeStatus_InvalidTransition_ThrowsAndKeepsStatus(
        WorkOrderStatus from, WorkOrderStatus to)
    {
        var workOrder = CreateWorkOrderWithStatus(from);

        Assert.Throws<InvalidOperationException>(() => workOrder.ChangeStatus(to));
        Assert.Equal(from, workOrder.Status);
    }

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