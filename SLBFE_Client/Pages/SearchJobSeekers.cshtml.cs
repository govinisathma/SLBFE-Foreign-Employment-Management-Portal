using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SLBFE_Client.Pages
{
    [Authorize(Roles = "InternalOfficer")]
    public class SearchJobSeekersModel : PageModel
    {
        private readonly ApiService _apiService;

        public SearchJobSeekersModel(
            ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult>
        OnPostAsync(string nationalId)
        {
            var user =
                await _apiService.SearchJobSeeker(
                    nationalId);

            if (user == null)
            {
                TempData["Error"] =
                    "User not found";

                return Page();
            }

            return RedirectToPage(
                "/JobSeekerProfile",
                new { id = user.Id });
        }
    }
}
