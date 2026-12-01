using RepairDesk.Domain.WorkOrders;
using Xunit;

namespace RepairDesk.Domain.Tests.WorkOrders;

public class WorkOrderTests
{
    [Fact]
    public void NewWorkOrder_HasStatusRecived()
    {
        var workOrder = new WorkOrder();

        Assert.Equal(WorkOrderStatus.Recieved, workOrder.Status);
    }
}