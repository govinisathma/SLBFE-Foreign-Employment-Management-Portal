using SLBFE.Shared.Enums;



namespace SLBFE_API.Models
{
    public class Qualification
    {
        public int Id { get; set; }

        public QualificationType Category { get; set; }   // ✅ FIXED

        public string Title { get; set; } = "";

        public string Institution { get; set; } = "";     // ✅ ADD THIS

        public int StartYear { get; set; }

        public int? EndYear { get; set; } // nullable for ongoing studies

        public int UserId { get; set; }

        public User User { get; set; }

       


    }

   


}
