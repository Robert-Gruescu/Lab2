namespace ShoppingCart.Domain.ValueObjects;

public record Quantity(decimal Value, string Unit)
{
    public override string ToString() => $"{Value} {Unit}";
}
