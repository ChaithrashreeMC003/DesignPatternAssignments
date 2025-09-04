
using RepositoryPatternProduct.Data;
using System.Diagnostics;
using RepositoryPatternProduct.Repository;
internal class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();

        var repository = new ProductRepository(context);

        
        Console.WriteLine("GetAllProducts =");
        foreach (var product in repository.GetAllProducts())
        {
            Console.WriteLine($"{product.Id}: {product.Name} - {product.Price}");
        }

        
        Console.WriteLine("\nGetProductById(1) =");
        var singleProduct = repository.GetProductById(1);
        if (singleProduct != null)
            Console.WriteLine($"{singleProduct.Id}: {singleProduct.Name} - {singleProduct.Price}");
    }
}
