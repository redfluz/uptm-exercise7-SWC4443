using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Products;

public class EditModel(ApiService api) : PageModel
{
    [BindProperty]
    public Product Product { get; set; } = new();

    public List<Category>? Categories { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        var product = await api.GetAsync<Product>("products", id);
        if (product == null)
        {
            return NotFound();
        }

        Product = product;
        Categories = await api.GetListAsync<Category>("categories");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            // Reload categories to keep the dropdown populated
            Categories = await api.GetListAsync<Category>("categories");
            return Page();
        }

        try
        {
            // If PutAsync returns the updated product, capture it
            await api.PutAsync<Product, Product>("products", Product.Id, Product);

            TempData["Message"] = "Product updated successfully!";
            return Page();
        }
        catch (Exception ex)
        {
            // Log or display the error
            TempData["Error"] = $"Failed to update product: {ex.Message}";
            // Reload categories so the page can render properly
            Categories = await api.GetListAsync<Category>("categories");
            return Page();
        }
    }
}