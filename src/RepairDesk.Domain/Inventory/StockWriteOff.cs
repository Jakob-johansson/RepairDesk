namespace RepairDesk.Domain.Inventory;

public record StockWriteOff(int Quantity, WriteOffReason Reason);

