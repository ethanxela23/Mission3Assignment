using System;
using System.Collections.Generic;

namespace FoodBankInventory
{
    class Program
    {
        static List<FoodItem> inventory = new List<FoodItem>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Food Bank Inventory System");
                Console.WriteLine("1. Add Food Item");
                Console.WriteLine("2. Delete Food Item");
                Console.WriteLine("3. Print Current Food Items");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddFoodItem();
                        break;
                    case "2":
                        DeleteFoodItem();
                        break;
                    case "3":
                        PrintInventory();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddFoodItem()
        {
            Console.Clear();

            Console.Write("Enter food name: ");
            string name = Console.ReadLine();

            Console.Write("Enter category: ");
            string category = Console.ReadLine();

            int quantity;
            while (true)
            {
                Console.Write("Enter quantity: ");
                if (int.TryParse(Console.ReadLine(), out quantity) && quantity > 0)
                    break;

                Console.WriteLine("Quantity must be a positive number.");
            }

            DateTime expirationDate;
            while (true)
            {
                Console.Write("Enter expiration date (MM/DD/YYYY): ");
                if (DateTime.TryParse(Console.ReadLine(), out expirationDate))
                    break;

                Console.WriteLine("Invalid date format.");
            }

            inventory.Add(new FoodItem(name, category, quantity, expirationDate));

            Console.WriteLine("Food item added successfully!");
            Console.ReadKey();
        }

        static void DeleteFoodItem()
        {
            Console.Clear();

            if (inventory.Count == 0)
            {
                Console.WriteLine("No food items to delete.");
                Console.ReadKey();
                return;
            }

            PrintInventory();

            int index;
            while (true)
            {
                Console.Write("Enter the number of the item to delete: ");
                if (int.TryParse(Console.ReadLine(), out index) &&
                    index > 0 && index <= inventory.Count)
                    break;

                Console.WriteLine("Invalid selection.");
            }

            inventory.RemoveAt(index - 1);
            Console.WriteLine("Food item removed successfully!");
            Console.ReadKey();
        }

        static void PrintInventory()
        {
            Console.Clear();

            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty.");
            }
            else
            {
                for (int i = 0; i < inventory.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {inventory[i]}");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
