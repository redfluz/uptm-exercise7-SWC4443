using backend.Data;
using domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    /// <summary>
    /// Provides CRUD operations for product management.
    /// </summary>
    public class ProductService(AppDbContext context) : IProductService
    {
        /// <inheritdoc />
        public async Task<List<Product>> GetAllAsync()
        {
            // Include Category navigation
            return await context.Products
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <inheritdoc />
        public async Task<Product> CreateAsync(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
            return product;
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAsync(int id, Product product)
        {
            if (id != product.Id)
                return false;

            context.Entry(product).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return true;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await context.Products.FindAsync(id);
            if (product == null)
                return false;

            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return true;
        }
    }
}