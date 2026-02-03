using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartWareHouse
{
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
            // UPGRADE #1: DICTIONARY (SPEED) ⚡
            // Key = String (Name), Value = Product
            // Why: Finding an item is now instant (O(1)), instead of searching the whole pile.
            Dictionary<string, Product> inventory = new Dictionary<string, Product>();

            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- Welcome to Smart Warehouse (Pro Version) ---");
                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. View Inventory");
                    Console.WriteLine("3. Process Shipping");
                    Console.WriteLine("4. Run Low Stock Report");
                    Console.WriteLine("5. Exit");

                    string input = Console.ReadLine();

                    if (input == "1")
                    {
                        Console.Write("Enter product name: ");
                        string name = Console.ReadLine();

                        // Check duplicate BEFORE asking for details (Optimization)
                        if (inventory.ContainsKey(name))
                        {
                            Console.WriteLine($"Error: Product '{name}' already exists!");
                            continue; // Skip to next loop
                        }

                        try
                        {
                            Console.Write("Enter product price: ");
                            int price = int.Parse(Console.ReadLine());

                            // Note: We REMOVED the "if (price < 0)" check here!
                            // We are trusting the Product class to handle it now. 🛡️

                            Console.WriteLine("--- Select Product Category ---");
                            Console.WriteLine($"{(int)ItemCategory.Electronics}. Electronics");
                            Console.WriteLine($"{(int)ItemCategory.Clothing}. Clothing");
                            Console.WriteLine($"{(int)ItemCategory.Food}. Food");
                            Console.WriteLine($"{(int)ItemCategory.Furniture}. Furniture");
                            Console.WriteLine($"{(int)ItemCategory.Toys}. Toys");
                            Console.Write("Select category number: ");

                            int choiceID = int.Parse(Console.ReadLine());
                            ItemCategory choice = (ItemCategory)choiceID;

                            Product newProduct = null;

                            Console.Write("Enter Quantity: ");
                            int qty = int.Parse(Console.ReadLine());

                            if (choice == ItemCategory.Food) newProduct = new Apple(name, price, qty);
                            else if (choice == ItemCategory.Electronics) newProduct = new Laptop(name, price, qty);
                            else if (choice == ItemCategory.Clothing) newProduct = new Shirt(name, price, qty);
                            else
                            {
                                Console.WriteLine("Invalid category.");
                                continue;
                            }

                            // UPGRADE #2: ADDING TO DICTIONARY
                            if (newProduct != null)
                            {
                                inventory.Add(newProduct.Name, newProduct);
                                Console.WriteLine($"Success! Added {name} to inventory.");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid number format.");
                        }
                    }

                    else if (input == "2")
                    {
                        Console.WriteLine("--- Inventory ---");
                        // UPGRADE #3: LOOPING VALUES
                        // We iterate through 'inventory.Values' to get the Product objects
                        foreach (var product in inventory.Values)
                        {
                            Console.WriteLine($"Name: {product.Name}, Price: {product.Price}, Qty: {product.Quantity}");
                        }
                    }
                    else if (input == "3")
                    {
                        Console.WriteLine("--- Shipping Department ---");
                        Console.WriteLine("Enter product name to ship:");
                        string nameToShip = Console.ReadLine();

                        // UPGRADE #4: INSTANT LOOKUP (No loops!) ⚡
                        if (inventory.ContainsKey(nameToShip))
                        {
                            // We grab it directly using the Key
                            Product productToShip = inventory[nameToShip];

                            Console.WriteLine("Enter distance in miles:");
                            double distance = double.Parse(Console.ReadLine());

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
                        else
                        {
                            Console.WriteLine("Error: Product not found!");
                        }
                    }
                    else if (input == "4")
                    {
                        // Update LINQ to use .Values
                        var lowStockProducts = inventory.Values.Where(p => p.Quantity < 5).ToList();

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
                        break;
                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input.");
                }
            }
        }
    }

    // --- PARENT CLASS (PROFESSIONAL VERSION) ---
    class Product
    {
        // 1. All Fields changed to Properties for JSON compatibility
        public string Name { get; set; }

        // 2. THE VAULT (Private Backing Field) 🔒
        private int _price;

        // 3. THE GUARD (Validation Logic) 🛡️
        public int Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                {
                    _price = 0; // The Shield blocks the negative number!
                    Console.WriteLine("⚠️ WARNING: Class Shield blocked negative Price! Reset to 0.");
                }
                else
                {
                    _price = value;
                }
            }
        }

        public int Quantity { get; set; }

        public Product(string name, int price, int quantity)
        {
            this.Name = name;
            // The Constructor goes through the Guard too!
            this.Price = price;
            this.Quantity = quantity;
        }
    }

    interface IShippable
    {
        double CalculateShippingCost(double distance);
    }

    class Apple : Product, IShippable
    {
        public Apple(string name, int price, int quantity) : base(name, price, quantity) { }
        public double CalculateShippingCost(double distance)
        {
            return (0.50 * this.Quantity) + (0.05 * distance);
        }
    }

    class Laptop : Product, IShippable
    {
        public Laptop(string name, int price, int quantity) : base(name, price, quantity) { }
        public double CalculateShippingCost(double distance)
        {
            return 25.00 + (distance * 0.10);
        }
    }

    class Shirt : Product, IShippable
    {
        public Shirt(string name, int price, int quantity) : base(name, price, quantity) { }
        public double CalculateShippingCost(double distance)
        {
            return 0.02 * distance * this.Quantity;
        }
    }
}