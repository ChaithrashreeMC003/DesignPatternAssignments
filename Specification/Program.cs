using Specification.Repository;
using Specification.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Specification
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Mouse", Price = 1200 },
                new Product { Id = 2, Name = "Laptop", Price = 60000 },
                new Product { Id = 3, Name = "Keyboard", Price = 1500 },
                new Product { Id = 4, Name = "Monitor", Price = 8000 }
            };

            var repo = new ProductRepository(products);

            // Take user input
            Console.Write("Enter maximum price to filter products: ");
            string input = Console.ReadLine();
            if (!decimal.TryParse(input, out decimal maxPrice))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                return;
            }

            // Apply Specification
            var spec = new PriceLessThanSpecification(maxPrice);
            var filteredProducts = repo.Find(spec);

            // Output
            Console.WriteLine($"\nProducts under {maxPrice}:");
            foreach (var product in filteredProducts)
            {
                Console.WriteLine($"{product.Id}: {product.Name} - {product.Price}");
            }
        }
    
    }
}
