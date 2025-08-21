using Ecommerce.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _repo;
        public ProductsController(IProductRepository repo) => _repo = repo;

        // /Products
        public IActionResult Index()
        {
            ViewData["Categories"] = _repo.GetCategories();
            return View(_repo.GetAll());
        }

        // /Products/{category}/{id:int}
        public IActionResult Details(string category, int id)
        {
            var product = _repo.GetById(id);
            if (product is null || !product.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                return NotFound();

            return View(product);
        }

        // /Products/Filter/{category}/{priceRange}
        public IActionResult Filter(string category, string priceRange)
        {
            var parts = priceRange.Split('-');
            decimal min = decimal.Parse(parts[0]);
            decimal max = decimal.Parse(parts[1]);

            var results = _repo.Filter(category, min, max);
            ViewData["Category"] = category;
            ViewData["Range"] = priceRange;
            return View(results);
        }
    }
}
