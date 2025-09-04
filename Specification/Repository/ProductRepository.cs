using Specification.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Specification.Repository
{
    public class ProductRepository
    {
        private readonly List<Product> _products;

        public ProductRepository(List<Product> products)
        {
            _products = products;
        }

        public IEnumerable<Product> Find(ISpecification<Product> specification)
        {
            return _products.Where(p => specification.IsSatisfiedBy(p));
        }
    }

}
