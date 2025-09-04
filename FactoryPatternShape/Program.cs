using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryPatternShape
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter shape (Circle/Square): ");
            string shapeInput = Console.ReadLine();

            try
            {
                IShape shape = ShapeFactory.GetShape(shapeInput);
                shape.Draw();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}
