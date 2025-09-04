using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StratergyDiscount.Stratergies
{
    public class FestivalDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price)
        {
            return price - (price * 0.10m); // 10% off
        }
    }
}
