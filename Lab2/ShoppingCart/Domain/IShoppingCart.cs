using ShoppingCart.Domain.Entities;

namespace ShoppingCart.Domain;

public interface IShoppingCart
{
    string GetStatus();
    List<CartItem> GetItems();
}
