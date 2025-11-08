using backend.Data;
using domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    /// <summary>
    /// Provides CRUD operations for managing <see cref="Category"/> entities.
    /// ia digelar services layer.. untuk entity framework ia tidak digelar sebagai repository pattern
    /// </summary>
    public class CategoryService(AppDbContext context) : ICategoryService
    {
        /// <summary>
        /// Retrieves all categories from the database.
        /// </summary>
        /// <returns>
        /// A <see cref="List{T}"/> containing all <see cref="Category"/> entities.
        /// </returns>
        public async Task<List<Category>> GetAllAsync()
        {
            return await context.Categories.ToListAsync();
        }

        /// <summary>
        /// Retrieves a single category by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the category to retrieve.</param>
        /// <returns>
        /// The matching <see cref="Category"/> entity if found; otherwise, <c>null</c>.
        /// </returns>
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <summary>
        /// Creates a new category and saves it to the database.
        /// </summary>
        /// <param name="category">The <see cref="Category"/> entity to create.</param>
        /// <returns>
        /// The newly created <see cref="Category"/> entity, including any generated values (e.g., ID).
        /// </returns>
        public async Task<Category> CreateAsync(Category category)
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return category;
        }

        /// <summary>
        /// Updates an existing category in the database.
        /// </summary>
        /// <param name="id">The ID of the category to update.</param>
        /// <param name="category">The updated <see cref="Category"/> entity data.</param>
        /// <returns>
        /// <c>true</c> if the update was successful; otherwise, <c>false</c> (e.g., ID mismatch).
        /// </returns>
        public async Task<bool> UpdateAsync(int id, Category category)
        {
            if (id != category.Id)
                return false;

            context.Entry(category).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Deletes a category from the database by its ID.
        /// </summary>
        /// <param name="id">The ID of the category to delete.</param>
        /// <returns>
        /// <c>true</c> if the category was found and deleted; otherwise, <c>false</c>.
        /// </returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null)
                return false;
            
            var isUsed = await context.Products.AnyAsync(p => p.CategoryId == id);
            if (isUsed)
                throw new InvalidOperationException("Cannot delete category because it is used in one or more products.");
            
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
