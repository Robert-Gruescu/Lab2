using ShoppingCart.Domain.Entities;

namespace ShoppingCart.Domain.States;

public record EmptyCart() : IShoppingCart
{
    public string GetStatus() => "Empty";
    public List<CartItem> GetItems() => new();
}
