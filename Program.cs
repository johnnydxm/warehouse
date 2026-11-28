using System;
using System.Collections.Generic;
using System.Linq;

public record Product
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required decimal Price { get; init; }
    public required int Quantity { get; set; }
}

public class InventoryManager
{
    private List<Product> products = new();

    public void AddItem(Product item) => products.Add(item);
    

    /*public IReadOnlyList<Product> GetItems().   // unused method while we have kept the list private.”
    {
        return products.AsReadOnly();
    }*/

    public int FilterByType(string type)
    {
        return products.Count(product => product.Type == type);
    }

    public event Action<Product>? Lowstock;

    public void CheckQty()
    {
        foreach (var product in products)
        {
            if (product is { Quantity: < 10 })
            {
                Lowstock?.Invoke(product);
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        InventoryManager inv = new InventoryManager();
        inv.AddItem(new Product { Name = "Milk", Type = "Food", Price = 5.0m, Quantity = 8 });
        inv.AddItem(new Product { Name = "Laptop", Type = "Elec", Price = 900.0m, Quantity = 2 });
        inv.AddItem(new Product { Name = "Mouse", Type = "Elec", Price = 20.0m, Quantity = 40 });
        Console.WriteLine(inv.FilterByType("Elec"));
        inv.Lowstock += DisplayLowStock;
        inv.CheckQty();
    }

    private static void DisplayLowStock(Product product)
    {
        Console.WriteLine($"LOW!!!: {product.Name} q={product.Quantity}");
    }
}