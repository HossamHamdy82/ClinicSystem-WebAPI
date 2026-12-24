using ClinicSystem.Data.Entities;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Repos.Interfaces;

namespace ClinicSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct = default);
        Task<ClinicDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDTO> CreateClinicAsync(CreateClinicDTO clinicDTO, CancellationToken ct = default);
        Task<int> UpdateClinicAsync(int id, UpdateClinicDTO clinicDTO, CancellationToken ct = default);
        Task<int> UpdateClinicStatusAsync(int id, UpdateClinicStatusDTO statusDTO, CancellationToken ct = default);
        Task<int> DeleteClinicAsync(int id, CancellationToken ct = default);
    }
}
