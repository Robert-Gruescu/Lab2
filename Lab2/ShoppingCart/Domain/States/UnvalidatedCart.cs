using ShoppingCart.Domain.Entities;

namespace ShoppingCart.Domain.States;

public record UnvalidatedCart(List<CartItem> Items) : IShoppingCart
{
    public string GetStatus() => "Unvalidated";
    public List<CartItem> GetItems() => Items;
}
