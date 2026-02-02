using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartWareHouse
{
    // --- ENUMS ---
    // Syntax: "enum Name { Value1 = 1, ... }"
    // Why: Replaces "magic numbers" (1, 2, 3) with readable names.
    // Specifying "= 1" ensures 'Electronics' is always ID 1, even if we add new items later.
    enum ItemCategory
    {
        Electronics = 1,
        Clothing = 2,
        Food = 3,
        Furniture = 4,
        Toys = 5
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- GENERICS & LISTS ---
            // Syntax: List<Type> name = new List<Type>();
            // Why: <Product> enforces Type Safety. Only 'Product' objects (or its children) go here.
            List<Product> products = new List<Product>();

            // Syntax: while(true) creates an infinite loop.
            // Why: We need the menu to keep showing up until the user explicitly chooses "Exit".
            while (true)
            {
                try
                {
                    Console.WriteLine("--- Welcome to Smart Warehouse ---");
                    Console.WriteLine("1.Add Product");
                    Console.WriteLine("2.View Inventory");
                    Console.WriteLine("3.Process Shipping");
                    Console.WriteLine("4.Run Low Stock Report");
                    Console.WriteLine("5.Exit");

                    string input = Console.ReadLine();

                    if (input == "1")
                    {
                        Console.Write("Enter product name: ");
                        string name = Console.ReadLine();

                        // Nested Try/Catch to handle specific number format errors for Price/Qty
                        try
                        {
                            Console.Write("Enter product price: ");
                            // Syntax: int.Parse() converts String ("500") -> Int (500).
                            int price = int.Parse(Console.ReadLine());

                            if (price < 0)
                            {
                                Console.WriteLine("Price cannot be negative.");
                                return;
                            }

                            Console.WriteLine("--- Select Product Category ---");

                            // Syntax: (int)Enum.Value
                            // Why: This "Casts" the word 'Electronics' into the number '1' for the user to see.
                            Console.WriteLine($"{(int)ItemCategory.Electronics}. Electronics");
                            Console.WriteLine($"{(int)ItemCategory.Clothing}. Clothing");
                            Console.WriteLine($"{(int)ItemCategory.Food}. Food");
                            Console.WriteLine($"{(int)ItemCategory.Furniture}. Furniture");
                            Console.WriteLine($"{(int)ItemCategory.Toys}. Toys");

                            Console.Write("Select category number: ");
                            int choiceID = int.Parse(Console.ReadLine());

                            // Syntax: (ItemCategory)integer
                            // Why: Converts the User's input (1) back into our Enum (ItemCategory.Electronics)
                            ItemCategory choice = (ItemCategory)choiceID;

                            // --- POLYMORPHISM SETUP ---
                            // Syntax: ParentClass variable = null;
                            // Why: We need a variable that can hold ANY child (Apple, Laptop, etc.).
                            Product newProduct = null;

                            if (choice == ItemCategory.Food)
                            {
                                Console.Write("Enter Quantity: ");
                                int qty = int.Parse(Console.ReadLine());
                                // Syntax: new Apple(...)
                                // Why: We instantiate the specific Child class here.
                                newProduct = new Apple(name, price, qty);
                            }
                            else if (choice == ItemCategory.Electronics)
                            {
                                Console.Write("Enter Quantity: ");
                                int qty = int.Parse(Console.ReadLine());
                                newProduct = new Laptop(name, price, qty);
                            }
                            else if (choice == ItemCategory.Clothing)
                            {
                                Console.Write("Enter Quantity: ");
                                int qty = int.Parse(Console.ReadLine());
                                newProduct = new Shirt(name, price, qty);
                            }
                            else
                            {
                                Console.WriteLine("Invalid category.");
                                return;
                            }

                            // --- ADDING TO LIST ---
                            if (newProduct != null)
                            {
                                // Syntax: listName.Add(object)
                                // Why: This saves the temporary variable into permanent memory.
                                products.Add(newProduct);
                                Console.WriteLine($"Success! Added {name} to inventory.");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid number format.");
                            return;
                        }
                    }

                    else if (input == "2")
                    {
                        Console.WriteLine("--- Inventory ---");
                        // Syntax: foreach(var item in list)
                        // Why: Iterates through the list one by one. 
                        // 'product' here refers to the current item in the loop.
                        foreach (var product in products)
                        {
                            Console.WriteLine($"Name: {product.Name}, Price: {product.Price}, Qty: {product.Quantity}");
                        }
                    }
                    else if (input == "3")
                    {
                        Console.WriteLine("--- Shipping Department ---");
                        Console.WriteLine("Enter product name to ship:");
                        string nameToShip = Console.ReadLine();

                        // --- LINQ SYNTAX ---
                        // Syntax: list.FirstOrDefault(lambda_expression)
                        // Logic: "Look at 'p' (each product). If p.Name matches user input, return it. Else return null."
                        Product productToShip = products.FirstOrDefault(p => p.Name == nameToShip);

                        if (productToShip == null)
                        {
                            Console.WriteLine("Error: Product not found!");
                        }
                        else
                        {
                            Console.WriteLine("Enter distance in miles:");
                            double distance = double.Parse(Console.ReadLine());

                            // --- POLYMORPHISM CHECK ---
                            // Syntax: 'is' keyword with variable assignment pattern
                            // Why: Checks if the object HAS the interface methods. 
                            // If yes, creates a temporary variable 'shippableItem' ready to use.
                            if (productToShip is IShippable shippableItem)
                            {
                                double cost = shippableItem.CalculateShippingCost(distance);
                                Console.WriteLine($"Shipping for {productToShip.Name} will cost: ${cost}");
                            }
                            else
                            {
                                Console.WriteLine("This item cannot be shipped.");
                            }
                        }
                    }
                    else if (input == "4")
                    {
                        // --- LINQ FILTER ---
                        // Syntax: .Where(p => condition).ToList()
                        // Why: Creates a NEW list containing only items with Quantity < 5.
                        var lowStockProducts = products.Where(p => p.Quantity < 5).ToList();

                        if (lowStockProducts.Count == 0)
                        {
                            Console.WriteLine("All items are well-stocked!");
                        }
                        else
                        {
                            Console.WriteLine("\n--- Low Stock Report ---");
                            foreach (var product in lowStockProducts)
                            {
                                Console.WriteLine($"Name: {product.Name} | Remaining: {product.Quantity}");
                            }
                        }
                    }
                    else if (input == "5")
                    {
                        Console.WriteLine("Goodbye!");
                        break; // Syntax: break; exits the nearest loop (while(true)).
                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
    }

    // --- PARENT CLASS ---
    class Product
    {
        public string Name;
        public int Price;
        public int Quantity;

        // Constructor
        public Product(string name, int price, int quantity)
        {
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
        }
    }

    // --- INTERFACE ---
    // Syntax: interface IName
    // Why: Defines a "Contract". Any class using this MUST implement CalculateShippingCost.
    interface IShippable
    {
        double CalculateShippingCost(double distance);
    }

    // --- CHILD CLASSES ---
    // Syntax: class Child : Parent, Interface
    // 1. Inherits properties (Name, Price) from Product
    // 2. Inherits behavior requirements from IShippable
    class Apple : Product, IShippable
    {
        // Syntax: : base(name, price, quantity)
        // Why: Passes the incoming data UP to the Parent (Product) constructor to handle storage.
        public Apple(string name, int price, int quantity) : base(name, price, quantity) { }

        public double CalculateShippingCost(double distance)
        {
            // Custom Logic: Weight-based shipping
            return (0.50 * this.Quantity) + (0.05 * distance);
        }
    }

    class Laptop : Product, IShippable
    {
        public Laptop(string name, int price, int quantity) : base(name, price, quantity) { }

        public double CalculateShippingCost(double distance)
        {
            // Custom Logic: Insurance-based shipping
            return 25.00 + (distance * 0.10);
        }
    }

    class Shirt : Product, IShippable
    {
        public Shirt(string name, int price, int quantity) : base(name, price, quantity) { }

        public double CalculateShippingCost(double distance)
        {
            // Custom Logic: Flat-rate shipping
            return 0.02 * distance * this.Quantity;
        }
    }
}