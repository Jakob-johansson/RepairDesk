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

    [Fact]
    public void ChangeStatus_FromReceivedToDiagnosing_UpdatesStatus()
    {
        var workOrder = new WorkOrder();

        workOrder.ChangeStatus(WorkOrderStatus.Diagnosing);

        Assert.Equal(WorkOrderStatus.Diagnosing, workOrder.Status);
    }


}


