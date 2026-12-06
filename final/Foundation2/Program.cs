using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street", "Rexburg", "Idaho", "USA");

        Customer customer1 = new Customer(
            "James", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product(
            "Protein Powder", "P001", 45.99, 2));

        order1.AddProduct(new Product(
            "Creatine", "P002", 24.99, 1));

        order1.AddProduct(new Product(
            "Shaker Bottle", "P003", 9.99, 2));

        Address address2 = new Address(
            "456 King Street", "Toronto", "Ontario", "Canada");

        Customer customer2 = new Customer(
            "Michael", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product(
            "Dumbbells", "P004", 59.99, 2));

        order2.AddProduct(new Product(
            "Lifting Straps", "P005", 14.99, 1));

        Console.WriteLine("Order 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine();

        Console.WriteLine("Order 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}