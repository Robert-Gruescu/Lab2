using ShoppingCart.Domain;
using ShoppingCart.Domain.Entities;
using ShoppingCart.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Aplicație Coș de Cumpărături ===\n");

var cart = new ShoppingCartEntity();
cart.DisplayStatus();

Console.WriteLine("Adaug produse...");
cart.AddProduct(new CartItem(new ProductCode("P001"), "Laptop", new Quantity(1, "buc")));
cart.AddProduct(new CartItem(new ProductCode("P002"), "Mouse", new Quantity(2, "buc")));
cart.DisplayStatus();

Console.WriteLine("Validez coșul...");
var customer = new Customer("Robert Gruescu", new Address("Str. Libertății 10", "București"));
cart.Validate(customer);
cart.DisplayStatus();

Console.WriteLine("Plătesc coșul...");
cart.Pay();
cart.DisplayStatus();

Console.WriteLine("=== Sfârșit ===");
