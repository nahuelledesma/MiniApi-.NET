using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MiniApi.Data;
using MiniApi.Models;

namespace MiniApi.Repositories
{
    public class ProductRepositoryEF : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepositoryEF(ProductDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Product> GetAll()
        {
            // Devuelve solo productos activos
            return _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products
                .AsNoTracking()
                .FirstOrDefault(p => p.Id == id);
        }

        public Product Create(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));

            // Ensure CreatedAt and IsActive are set
            product.CreatedAt = product.CreatedAt == default ? DateTime.UtcNow : product.CreatedAt;
            product.IsActive = product.IsActive;

            _context.Products.Add(product);
            // Uso de la API async a nivel interno para persistir
            _context.SaveChangesAsync().GetAwaiter().GetResult();

            return product;
        }

        public bool Update(Product product)
        {
            if (product is null) throw new ArgumentNullException(nameof(product));

            var existing = _context.Products.FirstOrDefault(p => p.Id == product.Id);
            if (existing is null)
                return false;

            // Actualizar campos relevantes
            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.IsActive = product.IsActive;

            _context.Entry(existing).State = EntityState.Modified;
            _context.SaveChangesAsync().GetAwaiter().GetResult();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Products.FirstOrDefault(p => p.Id == id);
            if (existing is null)
                return false;

            // Soft delete
            existing.IsActive = false;
            _context.Entry(existing).State = EntityState.Modified;
            _context.SaveChangesAsync().GetAwaiter().GetResult();
            return true;
        }
    }
}