using ShoppingCart.Domain.Entities;

namespace ShoppingCart.Domain.States;

public record ValidatedCart(List<CartItem> Items, Customer Customer) : IShoppingCart
{
    public string GetStatus() => "Validated";
    public List<CartItem> GetItems() => Items;
}
