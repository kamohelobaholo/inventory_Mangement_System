using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace inventory_Mangement_System
{
    internal class Program
    {
        static string filepath = "inventory.json";
        static List<Item> inventory = new List<Item>();
        
        static void Main(string[] args)
        {
            LoadInventory();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Inventory Management System ===");
                Console.WriteLine("1. Add Item ");
                Console.WriteLine("2. Update Item");
                Console.WriteLine("3. Remove Item");
                Console.WriteLine("4. View All Items");
                Console.WriteLine("5. Search Item");
                Console.WriteLine("6. Sort Inventory");
                Console.WriteLine("7. Save & Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddItem();
                        break;
                    case "2": UpdateItem();
                        break;
                    case "3": RemoveItem();
                        break;
                    case "4": ViewItems();
                        break;
                    case "5": SearchItem();
                        break;
                    case "6": SortInventory();
                        break;
                    case "7": SaveInventory();Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Press Enter .");
                        Console.ReadLine();
                        break;


                }
                
               

                    
            }
        }
        public class Item
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Quantity { get; set; }
            public double Price { get; set; }
            public double TotalValue => Quantity * Price;
        }
        static void AddItem()
        {
            Console.Clear();
            Console.WriteLine("=== Add Item ===");
            Console.Write("Item ID: ");
            int id =  int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            inventory.Add(new Item
            {
                Id = id,
                Name = name,
                Quantity = quantity,
                Price = price
            });
            Console.WriteLine("Item added! Press Enter.");
            Console.ReadLine();



        }
        static void UpdateItem()
        {
            Console.Clear();
            Console.WriteLine("=== Update Item ===");
            Console.WriteLine("Enter item ID:");

            int id = int.Parse(Console.ReadLine());
            Item item = inventory.Find(i => i.Id == id);

            if (item == null)
            {
                Console.WriteLine("Item not found! Press Enter.");
                Console.ReadLine();
                return;
            }
            Console.Write("New Name (leave empty to skip): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                item.Name = newName;
            Console.Write("New Quantity (leave empty to skip): ");
            string newQty = Console.ReadLine();
            if (! string.IsNullOrWhiteSpace(newQty))
                item.Quantity = int.Parse(newQty);
            Console.Write("New Price (leave empty to skip): ");
            string newPrice = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newPrice))
                item.Price = double.Parse(newPrice);
            Console.WriteLine("Item updated! Press Enter. ");
            Console.ReadLine();
            
        }
        // ============Remove Item ==========//
        static void RemoveItem()
        {
            Console.Clear();
            Console.WriteLine("=== Remove Item ===");
            Console.Write("Enter Item ID: ");
            int id = int.Parse(Console.ReadLine());
            Item item = inventory.Find(i=> i.Id == id);
            if (item == null)
            {
                Console.WriteLine("Item not found! Press Enter. ");
                Console.ReadLine();
                return;
            }
            inventory.Remove(item);
            Console.WriteLine("Item removed! Press enter.");
            Console.ReadLine();
        }
        //================ View Items ==============//
        static void ViewItems()
        {
            Console.Clear();
            Console.WriteLine("=== All items ===");
            if (inventory.Count == 0)
            {
                Console.WriteLine("inventory is empty!");
          
            }
            else
            {
                foreach (var item in inventory)
                {
                    Console.WriteLine($"ID: {item.Id} |" +
                        $"{item.Name} |" + $"Qty: {item.Quantity} |" +
                        $"Price: {item.Price:C} |" + $"Total Value: {item.TotalValue:C}");

                }
            }
            Console.WriteLine("\nPress Enter.");
            Console.ReadLine();
        }
        //=============Search Item===============//
        static void SearchItem()
        {
            Console.Clear();
            Console.WriteLine("=== Search ===");
            Console.Write("Enter name keyword: ");
            string keyword = Console.ReadLine().ToLower();

            var results = inventory.FindAll(i => i.Name.ToLower().Contains(keyword));

            if (results.Count == 0)
            {
                Console.WriteLine("No matching items found!");
            }
            else
            {
                foreach(var item in results)
                {
                    Console.WriteLine($"ID: {item.Id} |" +
                        $"{item.Name} |" + $"Qty: {item.Quantity} |" +
                        $"Price: {item.Price:C}");
                }
            }
            Console.WriteLine("\nPess Enter.");
            Console.ReadLine();

        }
        //============ Sort Inventory ================//
        static void SortInventory()
        {
            Console.Clear();
            Console.WriteLine("==== Sort by ====");
            Console.WriteLine(" 1. Name ");
            Console.WriteLine("2. Quantity");
            Console.WriteLine("3. Price");
            Console.WriteLine("4.Total value");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    inventory.Sort((a, b)) => a.Name.CompareTo(b.Name);
                    break;
                case "2":
                    inventory.Sort((a, b)) => a.Quantity.CompareTo(b.Quantity);
                    break;
                case "3":
                    inventory.Sort((a, b)) => a.Price.CompareTo(b.Price);
                    break;
                case "4":
                    inventory.Sort((a, b)) => a.TotalValue.CompareTo(b.Price);
                    break;
                default:
                    Console.WriteLine("Invalid choice! Press Enter.");
                    Console.ReadLine();
                    return;
            }
            Console.WriteLine("Inventory sorted! Press Enter.");
            Console.ReadLine();
        }
        //============= Save to File ===========//
        static void SaveInventory()
        {
            string json = JsonSerializer.Serialize(inventory, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
        }
        //======= Load from File =======//
        static void LoadInventory()
        {
            if (File.Exists(filepath))
            {
                string json = File.ReadAllText(filepath);
                inventory = JsonSerializer.Deserialize<List<Item>>(json);
            }
        }
    }
        


    
}
