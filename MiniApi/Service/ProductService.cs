using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using MiniApi.Dtos;
using MiniApi.Models;
using MiniApi.Repositories;

namespace MiniApi.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductService> _logger;
        private const int MaxPageSize = 100;

        public ProductService(IProductRepository repository, ILogger<ProductService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public PagedResult<ProductReadDto> GetAll(string? name = null, decimal? minPrice = null, decimal? maxPrice = null, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;

            var query = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p => p.Name != null && p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Conteo antes de paginar
            var totalCount = query.Count();

            // Si min>max ya fue validado en controlador, pero manejamos defensivamente
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                return new PagedResult<ProductReadDto>
                {
                    Items = Array.Empty<ProductReadDto>(),
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0,
                    TotalPages = 0
                };
            }

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ProductToReadDto)
                .ToList();

            return new PagedResult<ProductReadDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

        public ProductReadDto? GetById(int id)
        {
            var product = _repository.GetById(id);
            if (product is null)
            {
                _logger.LogWarning("GetById: producto {Id} no encontrado.", id);
                return null;
            }

            return ProductToReadDto(product);
        }

        public ProductReadDto? Create(ProductCreateDto dto)
        {
            if (dto is null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Name))
                return null;

            if (dto.Price <= 0)
                return null;

            if (dto.Stock < 0)
                return null;

            var exists = _repository
                .GetAll()
                .Any(p => string.Equals(p.Name, dto.Name, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return null;

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = _repository.Create(product);
            if (created is not null)
            {
                _logger.LogInformation("Producto creado. Id: {Id}, Nombre: {Name}", created.Id, created.Name);
                return ProductToReadDto(created);
            }

            return null;
        }

        public ProductReadDto? Update(int id, ProductUpdateDto dto)
        {
            if (dto is null)
                return null;

            var existing = _repository.GetById(id);
            if (existing is null)
            {
                _logger.LogWarning("Update: producto {Id} no encontrado.", id);
                return null;
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
                return null;

            if (dto.Price <= 0)
                return null;

            if (dto.Stock < 0)
                return null;

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.Stock = dto.Stock;

            var ok = _repository.Update(existing);
            if (ok)
            {
                _logger.LogInformation("Producto actualizado. Id: {Id}", existing.Id);
                return ProductToReadDto(existing);
            }

            return null;
        }

        public ProductReadDto? Delete(int id)
        {
            var existing = _repository.GetById(id);
            if (existing is null)
            {
                _logger.LogWarning("Delete: producto {Id} no encontrado.", id);
                return null;
            }

            var dto = ProductToReadDto(existing);
            var ok = _repository.Delete(id);
            if (ok)
            {
                _logger.LogInformation("Producto eliminado. Id: {Id}", id);
                return dto;
            }

            return null;
        }

        private static ProductReadDto ProductToReadDto(Product p) =>
            new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock
            };
    }
}
