using System;
using System.Collections.Generic;
using System.Text;
using SLBFE.Shared.Enums;

namespace SLBFE.Shared.DTOs
{
    public class PendingDocumentDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = "";

        public string UserEmail { get; set; } = "";

        public string DocumentType { get; set; } = "";

        public DocumentStatus Status { get; set; }

        public string ViewUrl { get; set; } = "";
    }
}
