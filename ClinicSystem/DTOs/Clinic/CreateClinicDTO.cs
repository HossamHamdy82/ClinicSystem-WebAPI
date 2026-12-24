namespace ClinicSystem.DTOs.Clinic
{
    public class CreateClinicDTO
    {
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public bool Status { get; set; } = true;
    }
}
