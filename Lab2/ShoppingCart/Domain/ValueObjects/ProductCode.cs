namespace ShoppingCart.Domain.ValueObjects;

public record ProductCode(string Code)
{
    public override string ToString() => Code;
}
