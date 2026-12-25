namespace SLBFE.Shared.DTOs
{
    public class UserinfoupdateDto
    {
        
        public string? Profession { get; set; }
        //public string Email { get; set; } = "";
        public int? Age { get; set; }
        public string? Address { get; set; }


        public string? LocationName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public List<EmergencyContactDto> EmergencyContacts { get; set; }
        = new();
    }
}
