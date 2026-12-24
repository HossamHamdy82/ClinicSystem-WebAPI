using ClinicSystem.Data.Context;
using ClinicSystem.Data.Entities;
using ClinicSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicSystem.Repos.Classes
{
    public class DoctorRepo : GenericRepo<Doctor> , IDoctorRepo
    {
        private readonly ClinicDbContext _dbContext;

        public DoctorRepo(ClinicDbContext dbContext, ILogger<Doctor> logger) : base(dbContext, logger)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsWithDetailsAsync(CancellationToken ct = default)
        {
            return await _dbContext.Doctors.AsNoTracking().Include(d => d.Clinic).ToHashSetAsync(ct);                               
        }

        public async Task<Doctor?> GetDoctorDetailsByIdAsync(int id, bool Istracked, CancellationToken ct = default)
        {
            if(Istracked)
            {
                return await _dbContext.Doctors.AsTracking().Include(d => d.Clinic)
                                               .FirstOrDefaultAsync(d => d.Id == id, ct);
            }
            return await _dbContext.Doctors.AsNoTracking().Include(d => d.Clinic)
                                               .FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    }
}
