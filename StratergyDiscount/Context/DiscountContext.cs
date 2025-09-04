using StratergyDiscount.Stratergies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StratergyDiscount.Context
{
    public class DiscountContext
    {
        private readonly IDiscountStrategy _strategy;

        public DiscountContext(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal GetFinalPrice(decimal price)
        {
            return _strategy.ApplyDiscount(price);
        }
    }
}
