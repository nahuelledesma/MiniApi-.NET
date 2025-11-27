using System.Collections.Generic;
using MiniApi.Dtos;

namespace MiniApi.Service
{
    public interface IProductService
    {
        PagedResult<ProductReadDto> GetAll(string? name = null, decimal? minPrice = null, decimal? maxPrice = null, int page = 1, int pageSize = 10);
        ProductReadDto? GetById(int id);
        ProductReadDto? Create(ProductCreateDto dto);
        ProductReadDto? Update(int id, ProductUpdateDto dto);
        ProductReadDto? Delete(int id);
    }
}