using System;
using System.Collections.Generic;
using System.Text;

namespace SLBFE.Shared.DTOs
{
    public class PendingDocumentsResponseDto
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public List<PendingDocumentDto> Data { get; set; }
            = new();
    }
}
