using SLBFE.Shared.Enums;
using Microsoft.AspNetCore.Http;

namespace SLBFE.Shared.DTOs
{
    public class DocumentUploadDto
    {
        public DocumentType DocumentType { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
