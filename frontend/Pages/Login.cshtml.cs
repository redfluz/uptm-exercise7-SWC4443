using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace frontend.Pages;

public class LoginModel(ILogger<LoginModel> logger) : PageModel
{
    private readonly ILogger<LoginModel> _logger = logger;

    // Bound properties from the form
    [BindProperty]
    public required string Username { get; set; }

    [BindProperty]
    public required string Password { get; set; }

    [BindProperty]
    public bool RememberMe { get; set; }

    // For demo display
    public bool IsAuthenticated { get; set; } = false;
    public string? ErrorMessage { get; set; }

    // Hardcoded demo credentials (DO NOT USE IN PROD)
    private const string DemoUsername = "admin";
    private const string DemoPassword = "123456";

    public void OnGet()
    {
        // nothing special on GET
    }

    public IActionResult OnPost()
    {
        // Simple server-side check
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Username and password are required.";
            ModelState.AddModelError(string.Empty, ErrorMessage);
            return Page();
        }

        if (Username == DemoUsername && Password == DemoPassword)
        {
            HttpContext.Session.SetString("IsLoggedIn", "true");  

            return RedirectToPage("/Index");
        }
        else
        {
            ErrorMessage = "Invalid username or password.";
            ModelState.AddModelError(string.Empty, ErrorMessage);
            _logger.LogWarning("Demo login failed for {user}", Username);
            return Page();
        }
    }
}
