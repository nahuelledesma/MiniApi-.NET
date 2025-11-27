using System;
using System.Collections.Generic;
using System.Linq;
using MiniApi.Models;

namespace MiniApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _items = new();
        private int _nextId = 1;

        public IEnumerable<Product> GetAll()
        {
            // Devolver solo los productos activos
            return _items.Where(p => p.IsActive).ToList();
        }

        public Product? GetById(int id)
        {
            return _items.FirstOrDefault(p => p.Id == id);
        }

        public Product Create(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));

            product.Id = _nextId++;
            _items.Add(product);
            return product;
        }

        public bool Update(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));

            var existing = _items.FirstOrDefault(p => p.Id == product.Id);
            if (existing is null)
                return false;

            // Actualizar campos relevantes (incluyendo IsActive)
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Description = product.Description;
            existing.IsActive = product.IsActive;

            return true;
        }

        public bool Delete(int id)
        {
            var existing = _items.FirstOrDefault(p => p.Id == id);
            if (existing is null)
                return false;

            // Marcar como inactivo en lugar de eliminar
            existing.IsActive = false;
            return true;
        }
    }
}
