using Testing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Testing
{
    public interface IProductRepository
    {
        public IEnumerable<Product> GetAllProducts();//GetProducts();
        public Product GetProduct(int id);//created a new stubbed out method within our interface, that's intended to retrieve singular product information.
    }
}
