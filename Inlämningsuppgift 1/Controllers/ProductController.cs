using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_productService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var p = _productService.GetById(id);
            if(p == null) return NotFound();
            return Ok(p);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string q, [FromQuery] decimal? maxPrice)
        {
            var results = _productService.Search(q);
            if(maxPrice.HasValue)
                results = results.Where(x => x.Price <= maxPrice.Value).ToList();

            return Ok(results);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateProductRequest req)
        {
            if(string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name required.");

            var created = _productService.Create(req.Name, req.Price, req.Stock);

            var response = new CreateProductResponse { Id = created.Id };

            return CreatedAtAction(nameof(Get), response, created);
        }

        [HttpPost("{id}/stock/increase")]
        public IActionResult IncreaseStock(int id, [FromQuery] int amount)
        {
            if(amount <= 0) return BadRequest("Amount must be > 0");

            var ok = _productService.ChangeStock(id, amount);
            if(!ok) return NotFound();
            return Ok();
        }
    }
}
