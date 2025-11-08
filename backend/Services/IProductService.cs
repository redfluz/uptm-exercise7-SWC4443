using domain.Entities;

namespace backend.Services
{
    /// <summary>
    /// Defines operations for managing product entities.
    /// </summary>
    public interface IProductService
    {
        /// <summary>Gets all products with their categories.</summary>
        Task<List<Product>> GetAllAsync();

        /// <summary>Gets a specific product by ID.</summary>
        Task<Product?> GetByIdAsync(int id);

        /// <summary>Creates a new product record.</summary>
        Task<Product> CreateAsync(Product product);

        /// <summary>Updates an existing product record.</summary>
        Task<bool> UpdateAsync(int id, Product product);

        /// <summary>Deletes a product by ID.</summary>
        Task<bool> DeleteAsync(int id);
    }
}