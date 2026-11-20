using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the OnlineOrdering Project.");


        // Order 1: customer in the USA
        Address address1 = new Address("123 Maple Street", "Provo", "UT", "USA");
        Customer customer1 = new Customer("Emily Carter", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "NB-101", 3.50, 4));
        order1.AddProduct(new Product("Wireless Mouse", "WM-220", 18.99, 1));
        order1.AddProduct(new Product("Backpack", "BP-330", 42.00, 1));

        // Order 2: customer outside the USA
        Address address2 = new Address("74 Adaaman Street", "Accra", "Greater Accra", "Ghana");
        Customer customer2 = new Customer("Kofi Mensah", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Desk Lamp", "DL-410", 25.00, 2));
        order2.AddProduct(new Product("USB Cable", "UC-512", 6.75, 3));

        DisplayOrder(order1);
        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine($"Total Price: ${order.CalculateTotalCost().ToString("F2")}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }
}
