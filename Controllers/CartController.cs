using Ecommerce.Web.Extensions;
using Ecommerce.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class CartController : Controller
    {
        private const string CartKey = "CART_IDS";
        private readonly IProductRepository _repo;

        public CartController(IProductRepository repo) => _repo = repo;

        // /Cart
        public IActionResult Index()
        {
            var ids = HttpContext.Session.GetObject<List<int>>(CartKey) ?? new List<int>();
            var items = ids.Select(id => _repo.GetById(id)).Where(p => p != null)!.ToList();
            return View(items!);
        }

        // /Cart/Add/{id}
        [HttpPost]
        public IActionResult Add(int id)
        {
            var ids = HttpContext.Session.GetObject<List<int>>(CartKey) ?? new List<int>();
            if (!ids.Contains(id)) ids.Add(id);
            HttpContext.Session.SetObject(CartKey, ids);
            return RedirectToAction("Index");
        }

        // /Cart/Remove/{id}
        [HttpPost]
        public IActionResult Remove(int id)
        {
            var ids = HttpContext.Session.GetObject<List<int>>(CartKey) ?? new List<int>();
            ids.Remove(id);
            HttpContext.Session.SetObject(CartKey, ids);
            return RedirectToAction("Index");
        }
    }
}
