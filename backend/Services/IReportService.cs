using domain.Entities;

namespace backend.Services;

public interface IReportService
{
    Task<List<ProductReport>> GetProductReportAsync();
    Task<List<CategoryStatisticByProduct>> GetCategoryStatisticByProductAsync();
}