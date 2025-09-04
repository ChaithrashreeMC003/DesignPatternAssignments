using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern
{
    public class BasicOrder : IOrder
    {
        private readonly string _product;
        private readonly decimal _price;

        public BasicOrder(string product, decimal price)
        {
            _product = product;
            _price = price;
        }

        public string GetDescription()
        {
            return $"Product: {_product}";
        }

        public decimal GetTotal()
        {
            return _price;
        }
    }
}
