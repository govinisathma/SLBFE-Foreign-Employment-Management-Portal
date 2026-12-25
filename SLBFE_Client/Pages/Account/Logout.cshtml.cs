using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LogoutModel : PageModel
{
    public IActionResult OnPost()
    {
        // 🔥 delete JWT cookie
        Response.Cookies.Delete("JWT");

        return RedirectToPage("/Index");
    }
}