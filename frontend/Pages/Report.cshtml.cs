using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages;

public class ReportModel(ApiService api) : PageModel
{
    public List<ProductReport>? ProductReports { get; set; }
    public List<CategoryStatisticByProduct>? StatisticByProducts { get; set; }
    
    public decimal MaxPrice { get; set; } 
    
    // Max value for scaling the count bar chart
    public int MaxCategoryCount { get; set; }
    public async Task OnGet()
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        ProductReports = await api.GetListAsync<ProductReport>("Report/productReports");
        StatisticByProducts = await api.GetListAsync<CategoryStatisticByProduct>("Report/categoryStats");
        if (ProductReports != null && ProductReports.Any())
        {
            MaxPrice = ProductReports.Max(p => p.Price);
        }
        if (StatisticByProducts != null && StatisticByProducts.Any())
        {
            MaxCategoryCount = StatisticByProducts.Max(s => s.Count); 
        }
    }
}