using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Categories;

public class IndexModel(ApiService api) : PageModel
{
    public List<Category>? Categories { get; set; }

    public async Task OnGetAsync()
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        Categories = await api.GetListAsync<Category>("categories");
    }
}
