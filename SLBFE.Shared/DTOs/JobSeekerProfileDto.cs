using System;
using System.Collections.Generic;
using System.Text;

namespace SLBFE.Shared.DTOs
{
    public class JobSeekerProfileDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string NationalId { get; set; } = "";

        public string Profession { get; set; } = "";

        public DateTime DateOfBirth { get; set; }

        public string Address { get; set; } = "";

        public string LocationName{ get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public List<EmergencyContactDto> EmergencyContacts
        { get; set; } = new();
    }
}
