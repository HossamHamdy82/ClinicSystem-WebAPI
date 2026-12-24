using ClinicSystem.Data.Entities;

namespace ClinicSystem.Repos.Interfaces
{
    public interface IDoctorRepo : IGenericRepo<Doctor>
    {
        Task<Doctor?> GetDoctorDetailsByIdAsync(int id, bool Istracked, CancellationToken ct = default);
        Task<IEnumerable<Doctor>> GetAllDoctorsWithDetailsAsync(CancellationToken ct = default);
    }
}
