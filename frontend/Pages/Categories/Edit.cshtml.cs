using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Categories;

public class EditModel(ApiService api) : PageModel
{
    [BindProperty]
    public Category Category { get; set; } = null!;

    // Return IActionResult so we can return NotFound() if the category doesn't exist
    public async Task<IActionResult> OnGetAsync(int id)
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        try
        {
            var c = await api.GetAsync<Category>("categories", id);
            if (c == null)
            {
                return NotFound(); // avoids creating a default Category with missing required members
            }

            Category = c;
            return Page();
        }catch(Exception ex)
        {
            return RedirectToPage("/Categories/Index");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // If PutAsync returns the updated category, you can capture it
            await api.PutAsync<Category, Category>("categories", Category.Id, Category);

            TempData["Message"] = "Category updated successfully!";
            return Page();
        }
        catch (Exception ex)
        {
            // Log the error if you have a logger
            TempData["Error"] = $"Failed to update category: {ex.Message}";
            return Page();
        }
    }
}