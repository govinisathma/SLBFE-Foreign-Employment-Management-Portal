using SLBFE.Shared.Enums;

namespace SLBFE.Shared.DTOs
{
    public class QualificationDto
    {
        //public int Id { get; set; }
        public QualificationType Category { get; set; }

        public string Title { get; set; } = "";

        public string Institution { get; set; } = "";

        public int StartYear { get; set; }

        public int? EndYear { get; set; }
       
    }
}
