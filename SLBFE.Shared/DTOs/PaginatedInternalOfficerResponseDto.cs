using System;
using System.Collections.Generic;
using System.Text;

namespace SLBFE.Shared.DTOs
{
    public class PaginatedInternalOfficerResponseDto
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public List<InternalOfficerApprovalDto> Data { get; set; } = new();
    }
}
