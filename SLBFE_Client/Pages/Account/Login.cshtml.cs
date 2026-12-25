using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

public class LoginModel : PageModel
{
    private readonly ApiService _apiService;

    public LoginModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public LoginDto Login { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var token = await _apiService.Login(Login);

        if (string.IsNullOrEmpty(token))
        {
            ModelState.AddModelError("", "Invalid login");
            return Page();
        }

        Response.Cookies.Append("JWT", token, new CookieOptions
        {
            HttpOnly = true,

            // 🔥 IMPORTANT FOR LOCAL DEVELOPMENT
            Secure = false,

            // 🔥 important for cross-page navigation + API usage
            SameSite = SameSiteMode.Lax,

            Expires = DateTimeOffset.UtcNow.AddHours(1)
        });

        return RedirectToPage("/Dashboard");
    }
}