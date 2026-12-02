namespace RepairDesk.Domain.Devices;

public class Device
{
    public Guid Id { get; } = Guid.NewGuid();

    public string Brand { get; }
    public string Model { get; }
    public string? Imei { get; }

    public Device(string brand, string model, string? imei = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(brand);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        Brand = brand.Trim();
        Model = model.Trim();
        Imei = string.IsNullOrWhiteSpace(imei) ? null : imei.Trim();
    }
}