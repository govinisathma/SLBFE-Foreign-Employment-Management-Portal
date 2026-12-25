using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

namespace SLBFE_Client.Pages
{
    [Authorize]
    public class ForeignOfficersModel : PageModel
    {
        private readonly ApiService _apiService;

        public ForeignOfficersModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public PaginatedForeignOfficerResponseDto?
            Officers
        { get; set; }

        public async Task OnGetAsync(int currentPage = 1)
        {
            Officers =
                await _apiService.GetForeignOfficers(currentPage);
        }

        public async Task<IActionResult> OnPostVerifyAsync(
            int id,
            bool status)
        {

            Console.WriteLine($"Verify hit: {id} {status}");
            var success =
                await _apiService.VerifyOfficer(id, status);

            return new JsonResult(new
            {
                success
            });
        }
    }
}
