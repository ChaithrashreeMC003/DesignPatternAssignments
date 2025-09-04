using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern
{
    public class GiftWrapDecorator : IOrder
    {
        private readonly IOrder _order;
        private readonly decimal _giftWrapCost = 50;

        public GiftWrapDecorator(IOrder order)
        {
            _order = order;
        }

        public string GetDescription()
        {
            return _order.GetDescription() + " + Gift Wrap";
        }

        public decimal GetTotal()
        {
            return _order.GetTotal() + _giftWrapCost;
        }
    }

}
