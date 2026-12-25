using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

namespace SLBFE_Client.Pages
{
    [Authorize]
    public class VerifyUsersModel : PageModel
    {
        private readonly ApiService _apiService;

        public VerifyUsersModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public PaginatedUserApprovalResponseDto?
            Users
        { get; set; }

        public async Task OnGetAsync(
            int currentPage = 1)
        {
            Users =
                await _apiService
                    .GetPendingUsers(currentPage);
        }

        public async Task<IActionResult>
            OnPostVerifyAsync(
                int id,
                bool status)
        {
            var success =
                await _apiService
                    .VerifyUser(id, status);

            return new JsonResult(new
            {
                success
            });
        }
    }
}