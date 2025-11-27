using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniApi.Dtos;
using MiniApi.Service;

namespace MiniApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ILogger<ProductsController> _logger;
        private const int MaxPageSize = 100;

        public ProductsController(IProductService service, ILogger<ProductsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/products?name=&minPrice=&maxPrice=&page=1&pageSize=10
        [HttpGet]
        public IActionResult GetAll([FromQuery] string? name, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                return BadRequest("minPrice no puede ser mayor que maxPrice.");

            if (page < 1) return BadRequest("page debe ser >= 1.");
            if (pageSize < 1) return BadRequest("pageSize debe ser >= 1.");
            if (pageSize > MaxPageSize) pageSize = MaxPageSize;

            var paged = _service.GetAll(name, minPrice, maxPrice, page, pageSize);
            return Ok(paged);
        }

        // GET: api/products/{id}
        [HttpGet("{id}", Name = "GetProductById")]
        public IActionResult GetById(int id)
        {
            var product = _service.GetById(id);
            if (product is null)
            {
                _logger.LogWarning("GET: producto {Id} no encontrado.", id);
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult Create([FromBody] ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _service.Create(dto);
            if (created is null)
            {
                _logger.LogWarning("POST: creación de producto fallida. Nombre: {Name}", dto?.Name);
                return BadRequest();
            }

            _logger.LogInformation("POST: producto creado Id {Id}", created.Id);
            return CreatedAtRoute("GetProductById", new { id = created.Id }, created);
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = _service.Update(id, dto);
            if (updated is null)
            {
                _logger.LogWarning("PUT: producto {Id} no encontrado o validación fallida.", id);
                return NotFound();
            }

            _logger.LogInformation("PUT: producto actualizado Id {Id}", id);
            return Ok(updated);
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (deleted is null)
            {
                _logger.LogWarning("DELETE: producto {Id} no encontrado.", id);
                return NotFound();
            }

            _logger.LogInformation("DELETE: producto eliminado Id {Id}", id);
            return NoContent();
        }
    }
}
