using System;
using System.Collections.Generic;
using System.Text;

namespace SLBFE.Shared.DTOs
{
    public class PaginatedUserApprovalResponseDto
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public int TotalPages { get; set; }

        public List<UserApprovalDto> Data { get; set; }
            = new();
    }
}
