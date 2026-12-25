using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE_Client.Helpers;

public class DocumentsModel : PageModel
{
    public IActionResult OnGet()
    {
        var token = Request.Cookies["JWT"];

        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        var role = JwtHelper.GetRole(token);

        // BLOCK NON INTERNAL OFFICERS
        if (role != "InternalOfficer")
        {
            return RedirectToPage("/Dashboard");
        }

        return Page();
    }
}