using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Testing.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository repo;

        public ProductController(IProductRepository repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()//is IActionResult already predefined somewhere?
        {//utilizes the Query method, which queries all data within a given database.
            var products = repo.GetAllProducts();//assigning variable products to store values returned by the GetAllProducts method.
            return View(products);//returns a display of values stored within the variable products.
        }

        public IActionResult ViewProduct(int id)//utilizes the QuerySingle method, which only queries a single row of data (from the ProductRepository).
        {//ViewProduct has been defined here has a method, but a view instance of it was created after the fact, within the Product directory, under the Views directory.
            var product = repo.GetProduct(id);

            return View(product);
        }
    }
}
