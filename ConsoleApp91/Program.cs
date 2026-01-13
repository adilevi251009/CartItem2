using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp91
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CartItem item1 = new CartItem("Laptop", 2, 999.99);
            CartItem item2 = new CartItem("Smartphone", 3, 499.50);
            CartItem item3 = new CartItem("Headphones", 5, 79.99);
            CartItem item4 = new CartItem("Jeans", 1, 199.99);
            CartItem item5 = new CartItem("T-Shirt", 10, 19.99);
            CartItem item6 = new CartItem("Sweater", 4, 49.99);
            Console.WriteLine(item1);
            Console.WriteLine(item2);
            Console.WriteLine(item3);
            Console.WriteLine(item4);
            Console.WriteLine(item5);
            Console.WriteLine(item6);
            Console.WriteLine($"Total Price of {item1.GetProductName()}: {item1.TotalPrice()}");
            Console.WriteLine($"Total Price of {item2.GetProductName()}: {item2.TotalPrice()}");
            Console.WriteLine($"Total Price of {item3.GetProductName()}: {item3.TotalPrice()}");
            Console.WriteLine($"Total Price of {item4.GetProductName()}: {item4.TotalPrice()}");
            Console.WriteLine($"Total Price of {item5.GetProductName()}: {item5.TotalPrice()}");
            Console.WriteLine($"Total Price of {item6.GetProductName()}: {item6.TotalPrice()}");

            CartItem copyItem1 = new CartItem(item1);  //פעולה מעתיקה - Main
            Console.WriteLine($"Copy Item Of {item1.GetProductName()}: {copyItem1}");
            CartItem copyItem2 = new CartItem(item2);
            Console.WriteLine($"Copy Item Of {item2.GetProductName()}: {copyItem2}");
        }
    }
}
