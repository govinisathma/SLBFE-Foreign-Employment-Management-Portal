using System;
using System.Collections.Generic;
using System.Text;
using SLBFE.Shared.Enums;

namespace SLBFE.Shared.DTOs
{
    public class UpdateDocumentStatusDto
    {
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    }
}
