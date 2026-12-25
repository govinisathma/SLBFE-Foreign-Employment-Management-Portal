using System.Net.Http.Json;
using SLBFE.Shared.DTOs;
using System.Text.Json;
using System.Text.Json.Serialization;
using SLBFE.Shared.Enums;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> Register(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", dto);
        return response.IsSuccessStatusCode;
    }

    //public async Task<string?> Login(LoginDto dto)
    //{
    // var response = await _http.PostAsJsonAsync("api/Users/login", dto);

    //if (!response.IsSuccessStatusCode)
    //return null;

    //var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

    //return result?.Token;
    //}

    public async Task<string?> Login(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", dto);

        var content = await response.Content.ReadAsStringAsync();

        Console.WriteLine("API RESPONSE: " + content);

        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

        return result?.Token;
    }

    //to display header section in profile

    public async Task<UserProfileHeaderDto?> GetUserProfileHeader()
    {
        return await _http.GetFromJsonAsync<UserProfileHeaderDto>(
            "api/users/me");
    }


    public async Task<List<DocumentResponseDto>?> GetDocumentStatus()
    {
        var options = new JsonSerializerOptions
        {
            Converters =
        {
            new JsonStringEnumConverter()
        }
        };

        return await _http.GetFromJsonAsync<List<DocumentResponseDto>>(
            "api/me/documents",
            options
        );
    }

    public async Task<List<DocumentResponseDto>?> GetDocuments()
    {
        return await _http.GetFromJsonAsync<List<DocumentResponseDto>>(
            "api/me/documents"
        );
    }

    public async Task<UserinfoupdateDto?> GetUserInfo()
    {
        return await _http.GetFromJsonAsync<UserinfoupdateDto>(
            "api/users/me/info"
        );
    }

    public async Task<bool> UpdateUserInfo(UserinfoupdateDto dto)
    {
        var response = await _http.PatchAsJsonAsync(
            "api/users/me/info",
            dto
        );

        return response.IsSuccessStatusCode;
    }

    // =========================
    // UPLOAD DOCUMENT
    // =========================

    public async Task<bool> UploadDocument(DocumentUploadDto dto)
    {
        using var formData = new MultipartFormDataContent();

        // ENUM VALUE
        formData.Add(
            new StringContent(dto.DocumentType.ToString()),
            "DocumentType"
        );

        // FILE
        formData.Add(
            new StreamContent(dto.File.OpenReadStream()),
            "File",
            dto.File.FileName
        );

        var response = await _http.PostAsync(
            "api/me/documents",
            formData
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<List<QualificationDto>?> GetQualifications()
    {
        return await _http.GetFromJsonAsync<List<QualificationDto>>(
            "api/me/qualifications"
        );
    }

    public async Task<bool> AddQualification(QualificationDto dto)
    {
        var response = await _http.PostAsJsonAsync(
            "api/me/qualifications",
            dto
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteQualification(int id)
    {
        var response = await _http.DeleteAsync(
            $"api/me/qualifications/{id}"
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteDocument(int id)
    {
        var response = await _http.DeleteAsync($"api/me/documents/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<PendingDocumentsResponseDto?> GetPendingDocuments(
    int page = 1,
    int pageSize = 10)
    {
        return await _http.GetFromJsonAsync<PendingDocumentsResponseDto>(
            $"api/internal/documents?status=Pending&page={page}&pageSize={pageSize}"
        );
    }

    public async Task<bool> UpdateDocumentStatus(
    int id,
    DocumentStatus status)
    {
        var response = await _http.PatchAsync(
            $"api/documents/{id}?status={status}",
            null
        );

        return response.IsSuccessStatusCode;
    }

    //get internal and foreign officers for admin
    public async Task<PaginatedInternalOfficerResponseDto?> GetInternalOfficers(
    int page = 1,
    int pageSize = 10)
    {
        return await _http.GetFromJsonAsync<PaginatedInternalOfficerResponseDto>(
            $"api/admin/officers/internal?page={page}&pageSize={pageSize}"
        );
    }

    public async Task<PaginatedForeignOfficerResponseDto?>
    GetForeignOfficers(int page)
    {
        return await _http.GetFromJsonAsync
            <PaginatedForeignOfficerResponseDto>(
                $"api/admin/officers/foreign?page={page}&pageSize=10"
            );
    }

    public async Task<bool> VerifyOfficer(int id, bool status)
    {
        var response = await _http.PatchAsync(
            $"/api/admin/officers/{id}?isVerified={status}",
            null
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<PaginatedUserApprovalResponseDto?>
    GetPendingUsers(int page = 1)
    {
        return await _http.GetFromJsonAsync
            <PaginatedUserApprovalResponseDto>(
                $"api/internal/users?page={page}&pageSize=10"
            );
    }

    public async Task<bool> VerifyUser(
    int id,
    bool status)
    {
        var response = await _http.PatchAsync(
            $"api/internal/users/{id}/verify?isVerified={status}",
            null
        );

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeactivateUser(
    string nationalId)
    {
        var response =
            await _http.PatchAsync(
                $"api/internal/users/deactivate?nationalId={nationalId}",
                null);

        return response.IsSuccessStatusCode;
    }

    //for internal users to search
    public async Task<JobSeekerProfileDto?>
    SearchJobSeeker(string nationalId)
    {
        return await _http.GetFromJsonAsync<JobSeekerProfileDto>(
            $"api/internal/jobseekers/search?nationalId={nationalId}"
        );
    }

    //for internal users (user tab,qualifications, and status)
    public async Task<JobSeekerProfileDto?>
    GetJobSeekerUserInfo(int id)
    {
        return await _http.GetFromJsonAsync<JobSeekerProfileDto>(
            $"api/internal/jobseekers/{id}/userinfo"
        );
    }

    public async Task<List<QualificationDto>?>
    GetJobSeekerQualifications(int id)
    {
        var options = new JsonSerializerOptions();

        options.Converters.Add(
            new JsonStringEnumConverter()
        );

        return await _http.GetFromJsonAsync<List<QualificationDto>>(
            $"api/internal/jobseekers/{id}/qualifications",
            options
        );
    }



    public async Task<List<DocumentResponseDto>?>
    GetJobSeekerDocuments(int id)
    {

        var options = new JsonSerializerOptions
        {
            Converters =
        {
            new JsonStringEnumConverter()
        }
        };
        return await _http.GetFromJsonAsync<
            List<DocumentResponseDto>>(
            $"api/internal/jobseekers/{id}/documents",
            options
        );
    }

}