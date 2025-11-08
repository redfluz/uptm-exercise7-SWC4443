using backend.Services;
using domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// API controller for managing products.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IProductService service) : ControllerBase
    {
        /// <summary>Get all products.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await service.GetAllAsync();
            return Ok(products);
        }

        /// <summary>Get a single product by ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await service.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        /// <summary>Create a new product.</summary>
        [HttpPost]
        public async Task<ActionResult<Product>> Create(Product product)
        {
            var created = await service.CreateAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Update an existing product.</summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            var success = await service.UpdateAsync(id, product);
            if (!success) return BadRequest("ID mismatch or not found");
            return NoContent();
        }

        /// <summary>Delete a product by ID.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}