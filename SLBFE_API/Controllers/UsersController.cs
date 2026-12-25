using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SLBFE.Shared.DTOs;
using SLBFE.Shared.Enums;
using SLBFE_API.Data;
using SLBFE_API.Models;
using SLBFE_API.Services;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // methods go here
    //1
    /// <summary>
    /// Gets the currently authenticated user's profile header.
    /// </summary>
    /// <remarks>
    /// Returns Name, Email, National ID for UI header (in Profile) display.
    /// </remarks>
    [Authorize]
    [HttpGet("me")]
   
    public async Task<ActionResult<UserProfileHeaderDto>> GetUserProfileHeader()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var user = await _context.Users
            .Where(u => u.Id.ToString() == userId)
            .Select(u => new UserProfileHeaderDto
            {
                Name = u.Name,
                Email = u.Email,
                NationalId = u.NationalId
            })
            .FirstOrDefaultAsync();

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    //2
    /// <summary>
    /// Updates job seeker's profile information and emergency contacts.
    /// </summary>
    /// <remarks>
    /// Requires JobSeeker role. Updates basic profile fields and replaces all emergency contacts.
    /// </remarks>
    /// <returns>200 OK if updated successfully, 404 if user not found.</returns>
    [Authorize(Roles = "JobSeeker")]
    [HttpPatch("me/info")]
    public IActionResult UpdateProfile([FromBody] UserinfoupdateDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var user = _context.Users.Find(userId);

        if (user == null)
            return NotFound();

        user.Profession = dto.Profession;
        user.Age = dto.Age;
        user.Address = dto.Address;
        user.LocationName = dto.LocationName;
        user.Latitude = dto.Latitude;
        user.Longitude = dto.Longitude;

        _context.EmergencyContacts.RemoveRange(user.EmergencyContacts);

        foreach (var c in dto.EmergencyContacts)
        {
            user.EmergencyContacts.Add(new EmergencyContact
            {
                Name = c.Name,
                Relationship = c.Relationship,
                PhoneNumber = c.PhoneNumber
            });
        }

        _context.SaveChanges();

        return Ok("Profile updated");
    }

    //display user info in the tab
    /// <summary>
    /// Retrieves the authenticated job seeker's profile information.
    /// </summary>
    /// <remarks>
    /// Requires JobSeeker role. Returns basic profile details used in the user-info tab.
    /// </remarks>
    /// <returns>200 OK with user profile data, or 404 if user not found.</returns>

    [Authorize(Roles = "JobSeeker")]
    [HttpGet("me/info")]
    public IActionResult GetProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var user = _context.Users.Find(userId);

        if (user == null)
            return NotFound();
        var contacts = _context.EmergencyContacts
       .Where(c => c.UserId == userId)
       .Select(c => new EmergencyContactDto
       {
           Name = c.Name,
           Relationship = c.Relationship,
           PhoneNumber = c.PhoneNumber
       })
       .ToList();

        return Ok(new UserinfoupdateDto
        {
            Profession = user.Profession,
            Age = user.Age,
            Address = user.Address,
            LocationName = user.LocationName,
            Latitude = user.Latitude,
            Longitude = user.Longitude,

            EmergencyContacts = contacts
        });
    }

    /// <summary>
    /// Retrieve unverified internal officer accounts.
    /// </summary>
    /// <remarks>
    /// Returns a paginated list of internal officer accounts that are awaiting
    /// verification approval.
    /// </remarks>
    /// <param name="page">
    /// The page number to retrieve.
    /// </param>
    /// <param name="pageSize">
    /// The number of records to return per page.
    /// </param>
    /// <returns>
    /// Returns a paginated list of unverified internal officer accounts.
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpGet("/api/admin/officers/internal")]
    public IActionResult GetInternalOfficers(int page = 1, int pageSize = 10)
    {
        var query = _context.Users
            .Where(u => u.Role == UserRole.InternalOfficer && u.IsVerified == false)
            .OrderByDescending(u => u.Id);

        var total = query.Count();

        var data = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new InternalOfficerApprovalDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                NationalId = u.NationalId!,
                Role = u.Role.ToString(),
                IsVerified = u.IsVerified
            })
            .ToList();

        return Ok(new PaginatedInternalOfficerResponseDto
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize),
            Data = data
        });
    }

    /// <summary>
    /// Retrieve unverified foreign officer accounts.
    /// </summary>
    /// <remarks>
    /// Returns a paginated list of foreign officer accounts that are awaiting
    /// verification approval.
    /// </remarks>
    /// <param name="page">
    /// The page number to retrieve.
    /// </param>
    /// <param name="pageSize">
    /// The number of records to return per page.
    /// </param>
    /// <returns>
    /// Returns a paginated list of unverified foreign officer accounts.
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpGet("/api/admin/officers/foreign")]
    public IActionResult GetForeignOfficers(int page = 1, int pageSize = 10)
    {
        var query = _context.Users
            .Where(u => u.Role == UserRole.ForeignOfficer && u.IsVerified == false)
            .OrderByDescending(u => u.Id);

        var total = query.Count();

        var data = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new ForeignOfficerApprovalDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Affiliation = u.Affiliation!,
                Role = u.Role.ToString(),
                IsVerified = u.IsVerified
            })
            .ToList();

        return Ok(new PaginatedForeignOfficerResponseDto
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize),
            Data = data
        });
    }
    /// <summary>
    /// Verify officer account(internal or Foreign).
    /// </summary>
    /// <remarks>
    /// Allows an administrator to approve or revoke an officer's verification status.
    /// Only authenticated Internal Officers with administrator privileges can perform this action.
    /// </remarks>
    /// <param name="id">
    /// The unique identifier of the officer whose verification status is to be updated.
    /// </param>
    /// <param name="isVerified">
    /// The new verification status to assign to the officer.
    /// </param>
    /// <returns>
    /// Returns:
    /// <list type="bullet">
    /// <item><description>200 OK if the verification status is updated successfully.</description></item>
    /// <item><description>403 Forbidden if the authenticated user is not an administrator.</description></item>
    /// <item><description>404 Not Found if the specified user does not exist.</description></item>
    /// </list>
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpPatch("/api/admin/officers/{id}/")]
    public async Task<IActionResult> VerifyOfficer(int id, [FromQuery] bool isVerified)
    {
        var isAdmin = User.FindFirst("IsAdmin")?.Value == "True";

        if (!isAdmin)
            return Forbid("Only Admin can verify officers");

        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound("User not found");

        user.IsVerified = isVerified;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User verification updated",
            userId = user.Id,
            isVerified = user.IsVerified
        });
    }

    /// <summary>
    /// Returns a paginated list of unverified job seeker accounts.
    /// </summary>
    /// <param name="page">
    /// The page number to retrieve.
    /// </param>
    /// <param name="pageSize">
    /// The number of records to return per page.
    /// </param>
    /// <returns>
    /// Returns a paginated list of unverified job seeker accounts.
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpGet("/api/internal/users")]
    public IActionResult GetUnverifiedUsers(
    int page = 1,
    int pageSize = 10)
    {
        var query = _context.Users
            .Where(u =>
                u.Role == UserRole.JobSeeker &&
                !u.IsVerified && u.IsActive)
            .OrderByDescending(u => u.Id);

        var total = query.Count();

        var users = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.NationalId,
                u.IsVerified
            })
            .ToList();

        return Ok(new
        {
            page,
            pageSize,
            total,
            totalPages =
                (int)Math.Ceiling(
                    total / (double)pageSize),
            data = users
        });
    }
    /// <summary>
    /// Updates the verification status of a user account.
    /// </summary>
    /// <remarks>
    /// This endpoint allows an authenticated Internal Officer to verify or revoke
    /// the verification status of a registered user.
    /// </remarks>
    /// <param name="id">
    /// The unique identifier of the user whose verification status is to be updated.
    /// </param>
    /// <param name="isVerified">
    /// The verification status to assign to the user.
    /// </param>
    /// <returns>
    /// Returns:
    /// <list type="bullet">
    /// <item><description>200 OK if the verification status is updated successfully.</description></item>
    /// <item><description>404 Not Found if the specified user does not exist.</description></item>
    /// </list>
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpPatch("/api/internal/users/{id}/verification")]
    public async Task<IActionResult> VerifyUser(
    int id,
    [FromQuery] bool isVerified)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound("User not found");

        user.IsVerified = isVerified;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User verification updated",
            userId = user.Id,
            isVerified = user.IsVerified
        });
    }

    /// <summary>
    /// Deactivate a job seeker account.
    /// </summary>
    /// <remarks>
    /// Allows a verified Internal Officer to deactivate a job seeker account by
    /// setting its active status to false. Deactivated users cannot access the
    /// system until reactivated.
    /// </remarks>
    /// <param name="nationalId">
    /// The national ID of the job seeker to be deactivated.
    /// </param>
    /// <returns>
    /// Returns a success message if the account is deactivated, or an error if
    /// the user is not found or the officer is not authorized.
    /// </returns>
    [Authorize(Roles = "InternalOfficer")]
    [HttpPatch("/api/internal/users/deactivate")]
    public async Task<IActionResult> DeactivateUser(
    [FromQuery] string nationalId)
    {
        var isVerified =
            User.FindFirst("IsVerified")?.Value == "True";

        if (!isVerified)
            return Forbid();

        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.NationalId == nationalId &&
                u.Role == UserRole.JobSeeker);

        if (user == null)
            return NotFound("User not found");

        user.IsActive = false;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User deactivated successfully"
        });
    }

    //for internal users to search
    [Authorize(Roles = "InternalOfficer")]
    [HttpGet("/api/internal/jobseekers/search")]
    public IActionResult GetJobSeekerProfile(
    [FromQuery] string nationalId)
    {
        var isVerified =
            User.FindFirst("IsVerified")?.Value == "True";

        if (!isVerified)
            return Forbid();

        var user = _context.Users
            .FirstOrDefault(u =>
                u.NationalId == nationalId &&
                u.Role == UserRole.JobSeeker &&
                u.IsActive);

        if (user == null)
            return NotFound("Job seeker not found");

        return Ok(new
        {
            user.Id,
            user.Name,
            user.Email,
            user.NationalId,
            user.Profession,
            user.LocationName,
            user.Address,
            user.Latitude,
            user.Longitude
        });
    }

    //for internal users
    [Authorize(Roles = "InternalOfficer")]
    [HttpGet("/api/internal/jobseekers/{id}/userinfo")]
    public IActionResult GetUserInfo(int id)
    {
        var isVerified =
            User.FindFirst("IsVerified")?.Value == "True";

        if (!isVerified)
            return Forbid();

        var user = _context.Users
            .Include(u => u.EmergencyContacts)
            .FirstOrDefault(u =>
                u.Id == id &&
                u.Role == UserRole.JobSeeker);

        if (user == null)
            return NotFound();

        return Ok(new JobSeekerProfileDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            NationalId = user.NationalId ?? "",
            Profession = user.Profession ?? "",
            LocationName = user.LocationName,
            Address = user.Address ?? "",
            Latitude = user.Latitude,
            Longitude = user.Longitude,

            EmergencyContacts =
                user.EmergencyContacts
                .Select(e => new EmergencyContactDto
                {
                    Name = e.Name,
                    Relationship = e.Relationship,
                    PhoneNumber = e.PhoneNumber
                })
                .ToList()
        });
    }

    /// <summary>
    /// Searches active and verified job seekers based on their qualifications.
    /// </summary>
    /// <remarks>
    /// This endpoint allows verified foreign officers to discover job seekers
    /// by searching qualification information.
    ///
    /// Search criteria:
    /// - Qualification title (e.g., "MBA", "Electrician", "Project Management")
    /// - Optional qualification category (Education, Professional, Experience)
    ///
    /// Only job seekers who are:
    /// - Active (<c>IsActive = true</c>)
    /// - Verified (<c>IsVerified = true</c>)
    /// are included in the search results.
    ///
    /// Authentication:
    /// - Requires a valid JWT token
    /// - Accessible only to users with the <c>ForeignOfficer</c> role
    /// - The foreign officer account must be verified
    /// </remarks>
    /// <param name="keyword">
    /// Keyword used to search qualification titles.
    /// </param>
    /// <param name="category">
    /// Optional qualification category filter:
    /// Education, Professional, or Experience.
    /// </param>
    /// <returns>
    /// A list of matching job seekers including:
    /// - User ID
    /// - Name
    /// - Email
    /// - Profession
    /// - Age
    /// </returns>
    /// <response code="200">
    /// Matching job seekers retrieved successfully.
    /// </response>
    /// <response code="403">
    /// Forbidden - foreign officer account is not verified.
    /// </response>
    /// <response code="401">
    /// Unauthorized - missing or invalid token.
    /// </response>

    [Authorize(Roles = "ForeignOfficer")]
    [HttpGet("/api/foreign/jobseekers/search")]
    public IActionResult SearchJobSeekers(
    string keyword,
    QualificationType? category)
    {
        var isVerified =
            User.FindFirst("IsVerified")?.Value == "True";

        if (!isVerified)
            return Forbid();

        var query = _context.Users
            .Where(u =>
                u.Role == UserRole.JobSeeker &&
                u.IsActive &&
                u.IsVerified);

        query = query.Where(u =>
            u.Qualifications.Any(q =>
                (string.IsNullOrEmpty(keyword)
                 || q.Title.Contains(keyword))
                &&
                (!category.HasValue
                 || q.Category == category.Value)));

        var result = query
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Profession,
                u.Age
            })
            .ToList();

        return Ok(result);
    }



}
