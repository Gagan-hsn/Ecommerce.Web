using Ecommerce.Web.Models;

namespace Ecommerce.Web.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        IEnumerable<string> GetCategories();
        IEnumerable<Product> GetByCategory(string category);
        Product? GetById(int id);
        IEnumerable<Product> Filter(string category, decimal min, decimal max);
    }
}
