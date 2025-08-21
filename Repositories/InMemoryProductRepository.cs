using Ecommerce.Web.Models;

namespace Ecommerce.Web.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new()
        {
            new Product{ Id=1, Category="electronics", Name="Phone X", Price=49999 },
            new Product{ Id=2, Category="electronics", Name="Laptop Pro", Price=99999 },
            new Product{ Id=3, Category="books",       Name="C# in Depth", Price=2999 },
            new Product{ Id=4, Category="books",       Name="Clean Code",  Price=2499 },
            new Product{ Id=5, Category="clothing",    Name="Hoodie",      Price=1999 },
            new Product{ Id=6, Category="clothing",    Name="Jeans",       Price=2499 },
        };

        public IEnumerable<Product> GetAll() => _products;
        public IEnumerable<string> GetCategories() =>
            _products.Select(p => p.Category).Distinct().OrderBy(c => c);
        public IEnumerable<Product> GetByCategory(string category) =>
            _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
        public IEnumerable<Product> Filter(string category, decimal min, decimal max) =>
            _products.Where(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase) &&
                p.Price >= min && p.Price <= max);
    }
}
