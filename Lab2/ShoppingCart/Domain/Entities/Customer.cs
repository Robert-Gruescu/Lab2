using ShoppingCart.Domain.ValueObjects;

namespace ShoppingCart.Domain.Entities;

public class Customer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; }
    public Address Address { get; init; }

    public Customer(string name, Address address)
    {
        Name = name;
        Address = address;
    }

    public override string ToString() => $"{Name} ({Address})";
}
