using System;
using System.Collections.Generic;
using System.Text;

namespace SLBFE.Shared.DTOs
{
    public class ForeignOfficerApprovalDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Affiliation { get; set; } = "";

        public string Role { get; set; } = "";

        public bool IsVerified { get; set; }
    }
}
