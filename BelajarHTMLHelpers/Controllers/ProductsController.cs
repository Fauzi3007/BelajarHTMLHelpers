using BelajarHTMLHelpers.Models;

using Microsoft.AspNetCore.Mvc;

namespace BelajarHTMLHelpers.Controllers
{
    public class ProductsController : Controller
    {
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Description = "A powerful laptop.", Category = "Electronics", Price = 1200.00m, Quantity = 10 },
            new Product { Id = 2, Name = "Smartphone", Description = "A high-end smartphone.", Category = "Electronics", Price = 800.00m, Quantity = 20 },
            new Product { Id = 3, Name = "Desktop", Description = "A Performance Desktop", Category = "Electronics", Price = 1000.00m, Quantity = 15 }
        };

        public IActionResult List()
        {
            return View(_products);
        }

        public IActionResult Details(int id)
        {
            var product = _products.Find(p => p.Id == id);

            return View(product);
        }
    }
}