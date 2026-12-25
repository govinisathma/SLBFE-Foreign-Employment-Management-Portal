using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SLBFE_Client.Pages
{
    [Authorize]
    public class DeleteUserModel : PageModel
    {
        private readonly ApiService _apiService;

        public DeleteUserModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult>
            OnPostDeleteAsync(string nationalId)
        {
            var success =
                await _apiService
                    .DeactivateUser(nationalId);

            return new JsonResult(new
            {
                success
            });
        }
    }
}
