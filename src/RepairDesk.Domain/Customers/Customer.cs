namespace RepairDesk.Domain.Customers;

public class Customer
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Phone { get; }

    public Customer(string name, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Name = name.Trim();
        Phone = phone.Trim();
    }
}