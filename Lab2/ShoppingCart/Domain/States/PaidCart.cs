using ShoppingCart.Domain.Entities;

namespace ShoppingCart.Domain.States;

public record PaidCart(List<CartItem> Items, Customer Customer, DateTime PaymentDate) : IShoppingCart
{
    public string GetStatus() => "Paid";
    public List<CartItem> GetItems() => Items;
}
