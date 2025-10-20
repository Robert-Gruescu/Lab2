using ShoppingCart.Domain.ValueObjects;

namespace ShoppingCart.Domain.Entities;

public record CartItem(ProductCode Code, string Name, Quantity Quantity);
