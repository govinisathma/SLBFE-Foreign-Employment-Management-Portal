using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

public class ProfileModel : PageModel
{
    private readonly ApiService _api;

    public ProfileModel(ApiService api)
    {
        _api = api;
    }

    public UserProfileHeaderDto Profile { get; set; } = new();
    public List<DocumentResponseDto> Documents { get; set; } = new();
    public UserinfoupdateDto UserInfo { get; set; } = new();

    public async Task<IActionResult> OnGet()
    {
        var token = Request.Cookies["JWT"];

        if (string.IsNullOrEmpty(token))
            return RedirectToPage("/Account/Login");

        Profile = await _api.GetUserProfileHeader() ?? new();
        // USER INFO
        UserInfo =
            await _api.GetUserInfo() ?? new();


        return Page();
    }
}