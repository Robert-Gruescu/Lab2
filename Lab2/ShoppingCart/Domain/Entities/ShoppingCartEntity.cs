using ShoppingCart.Domain.States;

namespace ShoppingCart.Domain.Entities;

public class ShoppingCartEntity
{
    public Guid Id { get; } = Guid.NewGuid();
    public IShoppingCart State { get; private set; }

    public ShoppingCartEntity()
    {
        State = new EmptyCart();
    }

    public void AddProduct(CartItem item)
    {
        var newItems = State.GetItems();
        newItems.Add(item);
        State = new UnvalidatedCart(newItems);
    }

    public void Validate(Customer customer)
    {
        if (State is UnvalidatedCart unvalidated)
            State = new ValidatedCart(unvalidated.Items, customer);
    }

    public void Pay()
    {
        if (State is ValidatedCart validated)
            State = new PaidCart(validated.Items, validated.Customer, DateTime.Now);
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"Cart #{Id} este în starea: {State.GetStatus()}");
        Console.WriteLine("Produse:");
        foreach (var item in State.GetItems())
        {
            Console.WriteLine($"  - {item.Name} x {item.Quantity}");
        }
        Console.WriteLine();
    }
}
