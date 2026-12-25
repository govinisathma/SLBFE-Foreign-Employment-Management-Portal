using SLBFE.Shared.Enums;

namespace SLBFE_API.Models
{
    public class Document
    {
        public int Id { get; set; }

        public DocumentType DocumentType { get; set; }   // ✅ FIXED

        public string FileName { get; set; } = "";

        public string FilePath { get; set; } = "";

        public DocumentStatus Status { get; set; } = DocumentStatus.Pending; // ✅ FIXED

        public int UserId { get; set; }

        public User User { get; set; }

       


    }

  
}
