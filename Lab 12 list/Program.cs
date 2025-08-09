using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_12_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> products = new List<string>();
            List<int> stock = new List<int>();

            Console.WriteLine("Enter 10 product names and their stock:");

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Product Name: ");
                string name = Console.ReadLine();
                Console.Write("Stock: ");
                if (int.TryParse(Console.ReadLine(), out int count))
                {
                    products.Add(name);
                    if (count < 10)
                    {
                        count += 20;
                        Console.WriteLine("Restocked by +20.");
                    }
                    stock.Add(count);
                }
                else
                {
                    Console.WriteLine("Invalid stock.");
                    i--;
                }
            }

            Console.WriteLine("\nFinal Inventory:");
            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"{products[i]} - Stock: {stock[i]}");
            }
        }
    }
}
