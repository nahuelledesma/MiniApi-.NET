using System.Collections.Generic;
using MiniApi.Models;

namespace MiniApi.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        Product Create(Product product);
        bool Update(Product product);
        bool Delete(int id);
    }
}