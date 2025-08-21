using Ecommerce.Web.Constraints;
using Ecommerce.Web.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add MVC + Sessions
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register repository
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// Register custom route constraints
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("categoryName", typeof(CategoryRouteConstraint));
    options.ConstraintMap.Add("priceRange", typeof(PriceRangeRouteConstraint));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Complex Product Route: /Products/{category}/{id}
app.MapControllerRoute(
    name: "productDetails",
    pattern: "Products/{category:categoryName}/{id:int}",
    defaults: new { controller = "Products", action = "Details" });

// Complex Product Filter Route: /Products/Filter/{category}/{priceRange}
app.MapControllerRoute(
    name: "productFilter",
    pattern: "Products/Filter/{category:categoryName}/{priceRange:priceRange}",
    defaults: new { controller = "Products", action = "Filter" });

// Checkout (dynamic routing handled in controller)
app.MapControllerRoute(
    name: "checkout",
    pattern: "Checkout",
    defaults: new { controller = "Checkout", action = "Index" });

// Cart
app.MapControllerRoute(
    name: "cart",
    pattern: "Cart",
    defaults: new { controller = "Cart", action = "Index" });

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();

// For tests
public partial class Program { }
