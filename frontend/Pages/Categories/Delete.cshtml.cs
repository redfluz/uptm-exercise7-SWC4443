using domain.Entities;
using frontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages.Categories;

public class DeleteModel(ApiService api) : PageModel
{
    [BindProperty]
    public Category Category { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        TempData["Message"] = null;
        TempData["Error"] = null;
        try
        {
            var c = await api.GetAsync<Category>("categories", id);
            if (c == null)
            {
                return NotFound(); // safer than creating a new Category
            }

            Category = c;
            return Page();
        }catch(Exception ex)
        {
            return RedirectToPage("/Categories/Index");
        }
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            await api.DeleteAsync("categories", id);
            TempData["Message"] = "Category deleted successfully!";
        }
        catch (Exception ex)
        {
            // Log the exception if needed

            // Customize message based on exception or just show a generic one
            TempData["ErrorMessage"] = "Failed to delete category. It might have already been deleted.";
            // just redirect to main page.. dont explain
            return RedirectToPage("/");
        }

        return RedirectToPage("/Categories/Index");
    }
}