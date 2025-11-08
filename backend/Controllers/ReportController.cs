using backend.Services;
using domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

/// <summary>
/// API controller for managing products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportController(IReportService service) : ControllerBase
{
    // 1. GetProductReport: Maps to GET api/Report/products
    /// <summary>Get all products with category .</summary>
    [HttpGet("productReports")] 
    public async Task<ActionResult<IEnumerable<ProductReport>>> GetProductReport()
    {
        var products = await service.GetProductReportAsync();
        return Ok(products);
    }

    // 2. GetCategoryStatisticByProduct: Maps to GET api/Report/category-stats
    /// <summary>Get category statistics by product count.</summary>
    [HttpGet("categoryStats")] // Provide a distinct route template
    public async Task<ActionResult<IEnumerable<CategoryStatisticByProduct>>> GetCategoryStatisticByProduct()
    {
        var stats = await service.GetCategoryStatisticByProductAsync();
        return Ok(stats);
    }
}