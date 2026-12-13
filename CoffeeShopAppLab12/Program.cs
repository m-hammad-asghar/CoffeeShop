using CoffeeShopAppLab12;
using System;
namespace CoffeeShopAppLab12
{
    class Program
    {
        static void Main(string[] args)
        {
            CoffeeShop shop = new CoffeeShop(50, 250m);
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            int added = ReadInt("Enter quantity to add: ");
                            Console.WriteLine("Stock updated. Remaining: " + shop.AddCoffee(added));
                            break;

                        case "2":
                            int removed = ReadInt("Enter quantity to subtract: ");
                            Console.WriteLine("Stock updated. Remaining: " + shop.SubtractCoffee(removed));
                            break;

                        case "3":
                            Console.WriteLine("Remaining coffee: " + shop.RemainingCoffee());
                            break;

                        case "4":
                            Console.Write("Enter customer name: ");
                            string name = Console.ReadLine();
                            int qty = ReadInt("Enter quantity: ");
                            PreOrder order = shop.PreOrderBooking(name, qty);
                            Console.WriteLine("Pre-order booked. Order ID: " + order.Id);
                            break;

                        case "5":
                            int id = ReadInt("Enter order ID: ");
                            Console.WriteLine(shop.GenerateInvoice(id));
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("===== COFFEE SHOP =====");
            Console.WriteLine("1. Add Coffee");
            Console.WriteLine("2. Subtract Coffee");
            Console.WriteLine("3. Remaining Coffee");
            Console.WriteLine("4. Pre-order Booking");
            Console.WriteLine("5. Invoice");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
        }

        static int ReadInt(string message)
        {
            Console.Write(message);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid number. " + message);
            }
            return value;
        }
    }
}