using System.ComponentModel.DataAnnotations;
using SLBFE.Shared.Enums;

namespace SLBFE_API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public string? NationalId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public int? Age { get; set; }

        public string? Address { get; set; }
        public string? LocationName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? Profession { get; set; }

        [Required]
        public string Email { get; set; } = "";

        public string? Affiliation { get; set; }

        [Required]
        public string PasswordHash { get; set; } = "";

        

        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool IsAdmin { get; set; } = false;

        // 🔥 RELATIONSHIPS
        public List<Qualification> Qualifications { get; set; } = new();
        public List<Document> Documents { get; set; } = new();
      
        public List<Complaint> Complaints { get; set; } = new();

        public ICollection<EmergencyContact> EmergencyContacts { get; set; }
         = new List<EmergencyContact>();
    }

  
}