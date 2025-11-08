using domain.Entities;

namespace backend.Services
{
    /// <summary>
    /// Defines the contract for category-related data operations.
    /// Provides asynchronous CRUD methods for managing <see cref="Category"/> entities.
    ///  ini adalah interface  yang digunakan di service dan dependency injection di controller
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Retrieves all categories from the data source.
        /// </summary>
        /// <returns>
        /// A <see cref="List{T}"/> containing all <see cref="Category"/> entities.
        /// </returns>
        Task<List<Category>> GetAllAsync();

        /// <summary>
        /// Retrieves a category by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the category to retrieve.</param>
        /// <returns>
        /// The matching <see cref="Category"/> entity if found; otherwise, <c>null</c>.
        /// </returns>
        Task<Category?> GetByIdAsync(int id);

        /// <summary>
        /// Creates a new category and saves it to the data source.
        /// </summary>
        /// <param name="category">The <see cref="Category"/> entity to create.</param>
        /// <returns>
        /// The newly created <see cref="Category"/> entity, including any generated values (e.g., ID).
        /// </returns>
        Task<Category> CreateAsync(Category category);

        /// <summary>
        /// Updates an existing category in the data source.
        /// </summary>
        /// <param name="id">The ID of the category to update.</param>
        /// <param name="category">The updated <see cref="Category"/> entity data.</param>
        /// <returns>
        /// <c>true</c> if the update succeeded; otherwise, <c>false</c> (for example, if the IDs do not match).
        /// </returns>
        Task<bool> UpdateAsync(int id, Category category);

        /// <summary>
        /// Deletes a category from the data source by its ID.
        /// </summary>
        /// <param name="id">The ID of the category to delete.</param>
        /// <returns>
        /// <c>true</c> if the category was found and deleted; otherwise, <c>false</c>.
        /// </returns>
        Task<bool> DeleteAsync(int id);
    }
}
