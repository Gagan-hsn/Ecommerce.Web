using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Routing;

namespace Ecommerce.Web.Constraints
{
    public class PriceRangeRouteConstraint : IRouteConstraint
    {
        private static readonly Regex Pattern = new(@"^\d+(\.\d+)?-\d+(\.\d+)?$", RegexOptions.Compiled);

        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey,
                          RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var raw) || raw is null) return false;
            var text = raw.ToString()!;
            if (!Pattern.IsMatch(text)) return false;

            var parts = text.Split('-');
            if (!decimal.TryParse(parts[0], out var min)) return false;
            if (!decimal.TryParse(parts[1], out var max)) return false;
            return min <= max;
        }
    }
}
