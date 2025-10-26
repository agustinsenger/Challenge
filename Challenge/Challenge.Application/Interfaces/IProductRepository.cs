using Challenge.Domain.Models;

namespace Challenge.Application.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        IEnumerable<Product> Search(string name);
        IEnumerable<Product> GetByCategory(int categoryId);
        Product Add(Product entity);
        Product? Update(Product entity);
        bool Delete(int id);
    }
}