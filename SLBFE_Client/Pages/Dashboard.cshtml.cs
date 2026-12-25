using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DashboardModel : PageModel
{
    public IActionResult OnGet()
    {
        var token = Request.Cookies["JWT"];

        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        return Page();
    }
}