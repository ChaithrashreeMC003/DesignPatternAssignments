using StratergyDiscount.Context;
using StratergyDiscount.Stratergies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StratergyDiscount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter price: ");
            string priceInput = Console.ReadLine();

            if (!decimal.TryParse(priceInput, out decimal price) || price <= 0)
            {
                Console.WriteLine("Invalid price entered!");
                return;
            }

            Console.Write("Enter discount type (Festival / Regular): ");
            string discountType = Console.ReadLine()?.Trim();

            IDiscountStrategy strategy;

            if (string.Equals(discountType, "Festival", StringComparison.OrdinalIgnoreCase))
            {
                strategy = new FestivalDiscount();
            }
            else if (string.Equals(discountType, "Regular", StringComparison.OrdinalIgnoreCase))
            {
                strategy = new RegularDiscount();
            }
            else
            {
                Console.WriteLine("Invalid discount type entered!");
                return;
            }

            var context = new DiscountContext(strategy);
            decimal finalPrice = context.GetFinalPrice(price);

            Console.WriteLine($"Final Price after {discountType} Discount: {finalPrice}");
        }
    
    }
}
