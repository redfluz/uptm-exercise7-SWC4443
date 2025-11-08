using backend.Data;
using domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class ReportService(AppDbContext context) : IReportService
{
    public async Task<List<ProductReport>> GetProductReportAsync()
    {
        return await context.Products.Select( p => new ProductReport()
        {
            Category = p.Category!.Name,
            Product = p.Name ?? "",
            Price = p.Price ?? 0.00m 
        }).ToListAsync();
    }

    public async Task<List<CategoryStatisticByProduct>> GetCategoryStatisticByProductAsync()
    {
        return await context.Categories
            .Select(c => new CategoryStatisticByProduct
            {
                // The DTO property is 'Name', so assign to 'Name'
                Category = c.Name, 
                Count = c.Products!.Count()
            })
            .ToListAsync();
    }
}