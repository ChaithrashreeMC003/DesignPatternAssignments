using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Specification.Specifications
{
    public class PriceLessThanSpecification : ISpecification<Product>
    {
        private readonly decimal _maxPrice;

        public PriceLessThanSpecification(decimal maxPrice)
        {
            _maxPrice = maxPrice;
        }

        public bool IsSatisfiedBy(Product product)
        {
            return product.Price < _maxPrice;
        }
    }

}
