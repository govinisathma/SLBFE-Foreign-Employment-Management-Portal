using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

namespace SLBFE_Client.Pages
{
    [Authorize]
    public class InternalOfficersModel : PageModel
    {
        private readonly ApiService _apiService;

        public InternalOfficersModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public PaginatedInternalOfficerResponseDto?
            Officers
        { get; set; }

        public async Task OnGetAsync(int currentPage = 1)
        {
            Officers =
                await _apiService.GetInternalOfficers(currentPage);
        }

        // VERIFY OFFICER
        public async Task<IActionResult> OnPostVerifyAsync(
            int id,
            bool status)
        {
            var success =
                await _apiService.VerifyOfficer(id, status);

            if (!success)
            {
                return new JsonResult(new
                {
                    success = false
                });
            }

            return new JsonResult(new
            {
                success = true
            });
        }
    }
}
