using ClinicSystem.DTOs.Doctor;

namespace ClinicSystem.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync(CancellationToken ct = default);
        Task<DoctorDTO?> GetDoctorByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDTO?> CreateDoctorAsync(CreateDoctorDTO dto, CancellationToken ct = default);
        Task<int> UpdateDoctorAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default);
        Task<int> DeleteDoctorAsync(int id, CancellationToken ct = default);
    }
}
