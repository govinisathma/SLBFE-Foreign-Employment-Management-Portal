using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SLBFE.Shared.DTOs;
using SLBFE.Shared.Enums;
using SLBFE_API.Data;
using SLBFE_API.Models;

namespace SLBFE_API.Controllers
{
    [ApiController]
    [Route("/api/documents")]
    [Authorize] // 🔐 requires JWT token for all actions
    public class documentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public documentsController(AppDbContext context)
        {
            _context = context;
        }

        //1.Upload files
        /// <summary>
        /// Uploads or replaces a document for the currently authenticated job seeker.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a job seeker to upload a document based on the selected <see cref="DocumentType"/>.
        /// 
        /// If a document of the same type already exists (e.g., Birth Certificate, Passport, CV),
        /// the existing file will be deleted and replaced with the newly uploaded file.
        /// 
        /// Supported file types:
        /// - PDF (.pdf)
        /// - Images (.jpg, .jpeg, .png)
        /// 
        /// Maximum file size: 5 MB.
        /// 
        /// The uploaded document will be stored on the server and recorded in the database
        /// with a default status of <c>Pending</c>.
        /// 
        /// Authentication:
        /// - Requires a valid JWT token
        /// - Accessible only to users with the <c>JobSeeker</c> role
        /// </remarks>
        /// <param name="dto">
        /// The document upload data containing:
        /// - <c>File</c>: The file to upload
        /// - <c>DocumentType</c>: The type/category of the document
        /// </param>
        /// <returns>
        /// Returns a success message with the uploaded document type if successful.
        /// </returns>
        /// <response code="200">Document uploaded or replaced successfully</response>
        /// <response code="400">Invalid document type, file type, or file size</response>
        /// <response code="401">Unauthorized - invalid or missing token</response>
        /// <response code="404">User not found</response>
        [HttpPost("/api/me/documents")]
        [Authorize(Roles = "JobSeeker")]
        public IActionResult UploadDocument([FromForm] DocumentUploadDto dto)
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var user = _context.Users.Find(userId);

            if (user == null)
                return NotFound();

            // 🔹 Validate enum
            if (!Enum.IsDefined(typeof(DocumentType), dto.DocumentType))
                return BadRequest("Invalid document type");

            // 🔹 Validate file
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("No file uploaded");

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(dto.File.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                return BadRequest("Invalid file type");

            if (dto.File.Length > 5 * 1024 * 1024)
                return BadRequest("File too large");

            // =========================
            // 🔁 REPLACE LOGIC
            // 
            if (dto.DocumentType == DocumentType.BirthCertificate ||
                dto.DocumentType == DocumentType.Passport ||
                dto.DocumentType == DocumentType.CV)
            {
                var existingDoc = _context.Documents
                    .FirstOrDefault(d => d.UserId == userId && d.DocumentType == dto.DocumentType);

                if (existingDoc != null)
                {
                    try
                    {
                        var oldFullPath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            existingDoc.FilePath.TrimStart('/')
                        );

                        if (System.IO.File.Exists(oldFullPath))
                        {
                            System.IO.File.Delete(oldFullPath);
                        }
                    }
                    catch
                    {
                        // Optional: log error
                    }

                    _context.Documents.Remove(existingDoc);
                }
            }

            // =========================
            // 💾 SAVE NEW FILE

            var fileName = Guid.NewGuid() + ext;

            var folder = Path.Combine("Uploads", dto.DocumentType.ToString());

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                dto.File.CopyTo(stream);
            }

            // =========================
            // 🗄 SAVE DB RECORD

            var doc = new Document
            {
                DocumentType = dto.DocumentType,
                FileName = dto.File.FileName,
                FilePath = "/Uploads/" + dto.DocumentType + "/" + fileName,
                UserId = userId,
                Status = DocumentStatus.Pending
            };

            _context.Documents.Add(doc);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Document uploaded successfully",
                type = dto.DocumentType.ToString()
            });
        }




        //status tab
        /// <summary>
        /// Retrieves the document status overview for the currently authenticated job seeker.
        /// </summary>
        /// <remarks>
        /// This endpoint returns a complete list of all document types defined in the system,
        /// even if the user has not uploaded them yet.
        ///
        /// For each document type, it provides:
        /// - The document type name
        /// - The current upload/verification status (Pending, Approved, Rejected, NotUploaded)
        /// - Whether a document file exists for that type
        /// - A view URL to preview the uploaded document (if available)
        /// - A download URL to securely download the document (if available)
        ///
        /// This endpoint is intended for the "Status Tab" in the user profile UI, allowing
        /// users to track document submission and approval progress in one place.
        ///
        /// Authentication:
        /// - Requires a valid JWT token
        /// - Accessible only to users with the <c>JobSeeker</c> role
        /// </remarks>
        /// <returns>
        /// A list of document types with their current status and file access metadata.
        /// </returns>
        /// <response code="200">Document status retrieved successfully</response>
        /// <response code="401">Unauthorized - missing or invalid token</response>
        [Authorize(Roles = "JobSeeker")]
        [HttpGet("/api/me/documents")]
        public IActionResult GetDocuments()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var allTypes = Enum.GetValues(typeof(DocumentType)).Cast<DocumentType>();

            var docs = _context.Documents
                .Where(d => d.UserId == userId)
                .ToList();

            var result = docs.Select(doc => new DocumentResponseDto
            {
                Id = doc.Id,
                DocumentType = doc.DocumentType.ToString(),
                Status = doc.Status,
                HasFile = true,
                ViewUrl = $"/api/documents/{doc.Id}?download=false",
                DownloadUrl = $"/api/documents/{doc.Id}?download=true"
            });

            return Ok(result);
        }


        // VIEW / DOWNLOAD DOCUMENT
        /// <summary>
        /// Retrieves a user document by its ID and either displays it in the browser or downloads it.
        /// </summary>
        /// <param name="id">The ID of the document to retrieve.</param>
        /// <param name="download">
        /// If true, forces file download with original filename; 
        /// if false, the file is displayed in the browser (if supported).
        /// </param>
        /// <returns>
        /// The file content as a FileResult if the document exists and belongs to the authenticated user,
        /// otherwise returns NotFound.
        /// </returns>
        /// <remarks>
        /// This endpoint is protected and only accessible to authenticated users.
        /// It ensures that users can only access their own uploaded documents.
        /// Supported file types include PDF, JPG, JPEG, and PNG.
        /// </remarks>
        [Authorize]
        [HttpGet("/api/documents/{id}")]
        public IActionResult GetDocument(int id, bool download = false)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var isVerified = User.FindFirst("IsVerified")?.Value == "True";

            var query = _context.Documents.AsQueryable();

            // Job seekers can only view their own documents
            bool canViewAllDocuments = role == "InternalOfficer" && isVerified;

            if (!canViewAllDocuments)
            {
                // normal users can only access their own documents
                query = query.Where(d => d.UserId == userId);
            }

            var doc = query.FirstOrDefault(d => d.Id == id);

            if (doc == null)
                return NotFound();

            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                doc.FilePath.TrimStart('/')
            );

            Console.WriteLine("DB PATH:");
            Console.WriteLine(doc.FilePath);

            Console.WriteLine("FULL PATH:");
            Console.WriteLine(fullPath);

            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var contentType = GetContentType(fullPath);

            var fileBytes = System.IO.File.ReadAllBytes(fullPath);

            // DOWNLOAD FILE
            if (download)
            {
                return File(
                    fileBytes,
                    contentType,
                    doc.FileName
                );
            }

            // VIEW FILE
            return File(
                fileBytes,
                contentType
            );
        }

        // CONTENT TYPE HELPER
        private string GetContentType(string path)
        {
            var ext = Path.GetExtension(path).ToLower();

            return ext switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        //3
        /// <summary>
        /// Updates the status of a document (Approved, Rejected, Pending).
        /// </summary>
        /// <remarks>
        /// Allows an Internal Officer to change the status of a specific document by its ID.
        /// </remarks>
        /// <param name="id">Document ID</param>
        /// <param name="status">New document status</param>
        /// <returns>Confirmation message with updated status</returns>
        /// <response code="200">Status updated successfully</response>
        /// <response code="404">Document not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden (Internal Officer role required)</response>

        [Authorize(Roles = "InternalOfficer")]
        [HttpPatch("/api/documents/{id}")]
        public async Task<IActionResult> UpdateDocumentStatus(int id, [FromQuery] DocumentStatus status)
        {
            var isVerified =
                User.FindFirst("IsVerified")?.Value == "True";

            if (!isVerified)
            {
                return Forbid();
            }

            var document = await _context.Documents.FindAsync(id);

            if (document == null)
                return NotFound("Document not found");

            document.Status = status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Document status updated successfully",
                documentId = document.Id,
                newStatus = document.Status.ToString()
            });
        }

        /// <summary>
        /// Retrieves documents for internal officers by status.
        /// </summary>
        [Authorize(Roles = "InternalOfficer")]
        [HttpGet("/api/internal/documents")]
        public IActionResult GetDocuments(
            [FromQuery] DocumentStatus status = DocumentStatus.Pending,
            int page = 1,
            int pageSize = 10)
        {
            var isVerified =
                User.FindFirst("IsVerified")?.Value == "True";

            if (!isVerified)
            {
                return Forbid();
            }

            var query = _context.Documents
                .Include(d => d.User)
                .Where(d => d.Status == status)
                .OrderByDescending(d => d.Id);

            var totalCount = query.Count();

            var documents = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new PendingDocumentDto
                {
                    Id = d.Id,

                    UserName = d.User.Name,

                    UserEmail = d.User.Email,

                    DocumentType = d.DocumentType.ToString(),

                    Status = d.Status,

                    ViewUrl = $"/api/documents/{d.Id}?download=false"
                })
                .ToList();

            return Ok(new
            {
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                data = documents
            });
        }

        /// <summary>
        /// Deletes a document for the authenticated job seeker.
        /// </summary>
        [Authorize(Roles = "JobSeeker")]
        [HttpDelete("/api/me/documents/{id}")]
        public IActionResult DeleteDocument(int id)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var document = _context.Documents
                .FirstOrDefault(d => d.Id == id && d.UserId == userId);

            if (document == null)
                return NotFound();

            // delete file from disk
            try
            {
                var fullPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    document.FilePath.TrimStart('/')
                );

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
            catch
            {
                // optional logging
            }

            _context.Documents.Remove(document);
            _context.SaveChanges();

            return Ok("Document deleted successfully");
        }

        //for the internal users status
        [Authorize(Roles = "InternalOfficer")]
        [HttpGet("/api/internal/jobseekers/{id}/documents")]
        public IActionResult GetJobSeekerDocuments(int id)
        {
            var isVerified =
                User.FindFirst("IsVerified")?.Value == "True";

            if (!isVerified)
                return Forbid();

            var docs = _context.Documents
                .Where(d => d.UserId == id)
                .Select(doc => new DocumentResponseDto
                {
                    Id = doc.Id,
                    DocumentType =
                        doc.DocumentType.ToString(),

                    Status = doc.Status,

                    HasFile = true,

                    ViewUrl =
                        $"/api/documents/{doc.Id}?download=false",

                    DownloadUrl =
                        $"/api/documents/{doc.Id}?download=true"
                })
                .ToList();

            return Ok(docs);
        }

    }
}