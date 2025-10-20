namespace ShoppingCart.Domain.ValueObjects;

public record Address(string Street, string City)
{
    public override string ToString() => $"{Street}, {City}";
}
