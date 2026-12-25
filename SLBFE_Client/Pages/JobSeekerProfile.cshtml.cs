using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SLBFE.Shared.DTOs;

namespace SLBFE_Client.Pages
{
    [Authorize(Roles = "InternalOfficer")]
    public class JobSeekerProfileModel : PageModel
    {
        private readonly ApiService _apiService;

        public JobSeekerProfileModel(
            ApiService apiService)
        {
            _apiService = apiService;
        }

        public JobSeekerProfileDto?
            UserInfo
        { get; set; }

        public List<QualificationDto>?
            Qualifications
        { get; set; }

        public List<DocumentResponseDto>?
            Documents
        { get; set; }

        public async Task OnGetAsync(int id)
        {
            UserInfo =
                await _apiService
                .GetJobSeekerUserInfo(id);

            Qualifications =
                await _apiService
                .GetJobSeekerQualifications(id);

            Documents =
                await _apiService
                .GetJobSeekerDocuments(id);
        }
    }
}
