using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

public class RegisterModel : PageModel
{
    private readonly ApiService _apiService;

    public RegisterModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public RegisterDto Register { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var success = await _apiService.Register(Register);

        if (success)
        {
            // AFTER REGISTER → GO LOGIN
            return RedirectToPage("/Account/Login");
        }

        ModelState.AddModelError("", "Registration failed");
        return Page();
    }
}