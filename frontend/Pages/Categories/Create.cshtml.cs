using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Categories;

public class CreateModel(ApiService api) : PageModel
{
    [BindProperty]
    public Category Category { get; set; } = null!;

    public void OnGet()
    {
        // No async call needed here unless you're loading related data
    }

    public async Task<IActionResult> OnPostAsync()
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // If you updated PostAsync to return the created object:
            var category = await api.PostAsync<Category, Category>("categories", Category);

            TempData["Message"] = "Category created successfully!";
            //return RedirectToPage("/Categories/Index");
            return RedirectToPage("/Categories/Edit", new { id = category?.Id });
        }
        catch (Exception ex)
        {
            // Log the error if you have a logger
            TempData["Error"] = $"Failed to create category: {ex.Message}";
            return Page();
        }
    }
}