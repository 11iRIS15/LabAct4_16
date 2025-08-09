using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> cart = new List<string>();
        int choice;

        do
        {
            Console.WriteLine("\n1. Add item");
            Console.WriteLine("2. Remove item");
            Console.WriteLine("3. View cart");
            Console.WriteLine("4. Clear cart");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter item to add: ");
                    cart.Add(Console.ReadLine());
                    Console.WriteLine("Item added.");
                    break;
                case 2:
                    Console.Write("Enter item to remove: ");
                    string item = Console.ReadLine();
                    if (cart.Remove(item))
                        Console.WriteLine("Item removed.");
                    else
                        Console.WriteLine("Item not found.");
                    break;
                case 3:
                    Console.WriteLine("Cart contents:");
                    foreach (var c in cart) Console.WriteLine("- " + c);
                    break;
                case 4:
                    cart.Clear();
                    Console.WriteLine("Cart cleared.");
                    break;
                case 5:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 5);
    }
}
