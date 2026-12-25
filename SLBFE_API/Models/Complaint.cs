using SLBFE.Shared.Enums;

namespace SLBFE_API.Models
{
    public class Complaint
    {
            
        public int Id { get; set; }

        public string Message { get; set; } = "";

        public string? Reply { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsReplied { get; set; } = false;

        // Who submitted it (logged-in user)
        public int? UserId { get; set; }
        public User? User { get; set; }

        // For family complaint (non-logged users)
        public string? TargetNationalId { get; set; }

        public ComplaintType ComplaintType { get; set; } = ComplaintType.Worker;
        // worker / Family
    }
}

