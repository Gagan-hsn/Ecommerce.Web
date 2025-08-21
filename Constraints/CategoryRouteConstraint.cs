using Microsoft.AspNetCore.Routing;

namespace Ecommerce.Web.Constraints
{
    public class CategoryRouteConstraint : IRouteConstraint
    {
        private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        { "electronics", "books", "clothing" };

        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey,
                          RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var raw) || raw is null) return false;
            var cat = raw.ToString()!;
            return Allowed.Contains(cat);
        }
    }
}
