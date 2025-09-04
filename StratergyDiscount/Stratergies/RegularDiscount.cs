using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StratergyDiscount.Stratergies
{
    public class RegularDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price)
        {
            return price - (price * 0.05m); // 5% off
        }
    }
}
