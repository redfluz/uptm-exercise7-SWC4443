using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Products;

public class DeleteModel(ApiService api) : PageModel
{
    public Product? Product { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        try
        {
            var c = await api.GetAsync<Product>("products", id);
            if (c == null)
            {
                return NotFound(); // safer than creating a new Category
            }

            Product = c;
            return Page();
        }
        catch (Exception ex)
        {
            return RedirectToPage("/Products/Index");
        }

    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await api.DeleteAsync("products", id);
        return RedirectToPage("/Products/Index");
    }
}