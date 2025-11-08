using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Products;

public class CreateModel(ApiService api) : PageModel
{
    [BindProperty]
    public Product Product { get; set; } = new();

    public List<Category>? Categories { get; set; }

    public async Task OnGetAsync()
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        Categories = await api.GetListAsync<Category>("categories");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            // Reload categories if validation fails so the page can render properly
            Categories = await api.GetListAsync<Category>("categories");
            return Page();
        }

        try
        {
            // If your PostAsync now returns the created product, capture it
            var product = await api.PostAsync<Product, Product>("products", Product);

            TempData["Message"] = "Product created successfully!";
            //return RedirectToPage("/Products/Index");
            return RedirectToPage("/Products/Edit", new { id = product?.Id });

        }
        catch (Exception ex)
        {
            // Log or display the error
            TempData["Error"] = $"Failed to create product: {ex.Message}";
            // Reload categories so page can render properly
            Categories = await api.GetListAsync<Category>("categories");
            return Page();
        }
    }
}