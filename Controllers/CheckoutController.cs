using Ecommerce.Web.Extensions;
using Ecommerce.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class CheckoutController : Controller
    {
        private const string CartKey = "CART_IDS";
        private readonly IProductRepository _repo;

        public CheckoutController(IProductRepository repo) => _repo = repo;

        // /Checkout
        public IActionResult Index()
        {
            if (!AccountController.IsLoggedIn(HttpContext))
            {
                var returnUrl = Url.Action("Index", "Checkout")!;
                return RedirectToAction("Login", "Account", new { returnUrl });
            }

            var ids = HttpContext.Session.GetObject<List<int>>(CartKey) ?? new List<int>();
            var items = ids.Select(id => _repo.GetById(id)).Where(p => p != null)!.ToList();
            return View(items!);
        }

        [HttpPost]
        public IActionResult PlaceOrder()
        {
            if (!AccountController.IsLoggedIn(HttpContext))
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });

            HttpContext.Session.Remove(CartKey); // clear cart
            TempData["OrderPlaced"] = "Order placed successfully!";
            return RedirectToAction("Index", "Products");
        }
    }
}
