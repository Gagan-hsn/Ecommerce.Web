using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class AccountController : Controller
    {
        private const string LoginKey = "IS_LOGGED_IN";

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl ?? "/";
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password, string? returnUrl = null)
        {
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                HttpContext.Session.SetString(LoginKey, "true");
                return Redirect(returnUrl ?? "/");
            }

            ViewData["Error"] = "Invalid credentials.";
            ViewData["ReturnUrl"] = returnUrl ?? "/";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove(LoginKey);
            return RedirectToAction("Index", "Products");
        }

        public static bool IsLoggedIn(HttpContext http) =>
            http.Session.GetString(LoginKey) == "true";
    }
}
