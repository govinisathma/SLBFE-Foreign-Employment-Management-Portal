using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLBFE.Shared.DTOs;
using SLBFE.Shared.Enums;
using SLBFE_API.Data;
using SLBFE_API.Models;

namespace SLBFE_API.Controllers
{
    [ApiController]
    [Route("api/me/qualifications")]
    public class QualificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QualificationsController(AppDbContext context)
        {
            _context = context;
        }
        //if document upload failed--->


        /// <summary>
        /// Adds a qualification for the authenticated job seeker.
        /// </summary>
        /// <remarks>
        /// Supports 3 types of qualifications:
        /// Education, Professional, and Experience.
        /// </remarks>
        /// <returns>
        /// 200 OK if successfully added.
        /// 404 NotFound if user is not found.
        /// 400 BadRequest for invalid role or input.
        /// </returns>
        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        public IActionResult AddQualification(
        [FromBody] QualificationDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var user = _context.Users.Find(userId);

            if (user == null)
                return NotFound();

            var qualification = new Qualification
            {
                Category = dto.Category,
                Title = dto.Title,
                Institution = dto.Institution,
                StartYear = dto.StartYear,
                EndYear = dto.EndYear,
                UserId = user.Id
            };

            _context.Qualifications.Add(qualification);
            _context.SaveChanges();

            return Ok("Qualification added successfully");
        }


        /// <summary>
        /// Gets all qualifications for the currently authenticated job seeker.
        /// </summary>
        /// <returns>
        /// A list of qualifications including category, title, institution, start year, and end year.
        /// </returns>
        [Authorize(Roles = "JobSeeker")]
        [HttpGet]
        public IActionResult GetMyQualifications()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var qualifications = _context.Qualifications
                .Where(q => q.UserId == userId)
                .Select(q => new QualificationDto
                {
                    
                    Category = q.Category,
                    Title = q.Title,
                    Institution = q.Institution,
                    StartYear = q.StartYear,
                    EndYear = q.EndYear,
                   
                })
                .ToList();

            return Ok(qualifications);
        }

        /// <summary>
        /// Deletes a qualification for the authenticated job seeker.
        /// </summary>
        [Authorize(Roles = "JobSeeker")]
        [HttpDelete("{id}")]
        public IActionResult DeleteQualification(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var qualification = _context.Qualifications
                .FirstOrDefault(q =>
                    q.Id == id &&
                    q.UserId == userId);

            if (qualification == null)
                return NotFound();

            _context.Qualifications.Remove(qualification);

            _context.SaveChanges();

            return Ok("Qualification deleted successfully");
        }

        //for internal users//add idchange dto
        //for internal users
        [Authorize(Roles = "InternalOfficer")]
        [HttpGet("/api/internal/jobseekers/{id}/qualifications")]
        public IActionResult GetQualifications(int id)
        {
            var isVerified =
                User.FindFirst("IsVerified")?.Value == "True";

            if (!isVerified)
                return Forbid();

            var qualifications = _context.Qualifications
                .Where(q => q.UserId == id)
                .Select(q => new QualificationDto
                {
                    
                    Category = q.Category,
                    Title = q.Title,
                    Institution = q.Institution,
                    StartYear = q.StartYear,
                    EndYear = q.EndYear
                })
                .ToList();

            return Ok(qualifications);
        }
    }

   
    }