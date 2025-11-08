

using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Products;

public class IndexModel(ApiService api) : PageModel
{
    public List<Product>? Products { get; set; }

    public async Task OnGetAsync()
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        Products = await api.GetListAsync<Product>("products");
    }
}
