namespace ClinicSystem.DTOs.Clinic
{
    public class UpdateClinicDTO
    {
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}
