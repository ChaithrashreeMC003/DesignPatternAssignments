using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRSPatternOrder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var service = new OrderService();

            // Place an Order (Write)
            var order = new Order
            {
                CustomerId = 101,
                Items = new List<OrderItem>
                {
                    new OrderItem() { ProductName = "Mouse", Price = 500, Quantity = 2 },
                     new OrderItem() { ProductName = "Keyboard", Price = 1250, Quantity = 2 }
                }
            };
            service.PlaceOrder(order);

            // Fetch Order (Read)
            service.GetOrderById(1);
        }
    }
}
