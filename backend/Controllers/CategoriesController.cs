using domain.Entities;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// API controller that provides endpoints for managing <see cref="Category"/> entities.
    /// controller ialah router . ia tidak seharusnys ada logic ada data access semacam context.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        // ini digelar dependency injection
        private readonly ICategoryService _categoryService = categoryService;
        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        /// <returns>A list of all <see cref="Category"/> entities.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            try
            {
                var categories = await _categoryService.GetAllAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                // Log the exception if you have a logging service

                // Return a 500 Internal Server Error with a friendly message
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Retrieves a specific category by ID.
        /// </summary>
        /// <param name="id">The category ID.</param>
        /// <returns>The matching <see cref="Category"/> entity, or 404 if not found.</returns>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        /// <summary>
        /// Creates a new category.
        /// </summary>
        /// <param name="category">The <see cref="Category"/> to create.</param>
        /// <returns>The created <see cref="Category"/> with generated ID.</returns>
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory(Category category)
        {
            var created = await _categoryService.CreateAsync(category);
            return CreatedAtAction(nameof(GetCategory), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        /// <param name="id">The ID of the category to update.</param>
        /// <param name="category">The updated <see cref="Category"/> data.</param>
        /// <returns><see cref="NoContentResult"/> if successful, or 400 if IDs mismatch.</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category)
        {
            var success = await _categoryService.UpdateAsync(id, category);
            if (!success)
                return BadRequest("ID mismatch or update failed.");

            return NoContent();
        }

        /// <summary>
        /// Deletes a category by ID.
        /// </summary>
        /// <param name="id">The category ID to delete.</param>
        /// <returns><see cref="NoContentResult"/> if successful, or 404 if not found.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();
            
            await _categoryService.DeleteAsync(id);
            return NoContent(); // standard 204
        }
    }
}
