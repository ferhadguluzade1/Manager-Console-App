using Manager_Console_App;
using System;

namespace ManagerConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            var manager = new Manager<Product>();

            var product1 = new Product { Id = 1, Name = "Laptop", Price = 2500 };
            var product2 = new Product { Id = 2, Name = "Mouse", Price = 45 };

            manager.Add(product1);
            manager.Add(product2);
            manager.Add(product1); 

            Console.WriteLine("\nButun mehsullar:");
            manager.GetAll().ForEach(p => Console.WriteLine(p));

            Console.WriteLine("\nID 2 yenilenir...");
            manager.Update(new Product { Id = 2, Name = "Wireless Mouse", Price = 60 });

            Console.WriteLine("\nID 2 tapılır...");
            var found = manager.GetById(2);
            if (found != null)
                Console.WriteLine(found);

            Console.WriteLine("\nID 1 silinir...");
            manager.Remove(1);

            Console.WriteLine("\nSon siyahı:");
            manager.GetAll().ForEach(p => Console.WriteLine(p));

            Console.WriteLine("\nBitdi.");
        }
    }
}

