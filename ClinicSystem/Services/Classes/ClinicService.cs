using AutoMapper;
using ClinicSystem.Data.Entities;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Repos.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepo<Clinic> _repo;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepo<Clinic> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<ClinicDTO> CreateClinicAsync(CreateClinicDTO clinicDTO, CancellationToken ct = default)
        {
            var IsExists = await _repo.AnyAsync(c => c.Name == clinicDTO.Name, ct);
            if (IsExists)
                return null!;
            var clinic = _mapper.Map<Clinic>(clinicDTO);
            var result = await _repo.CreateTAsync(clinic, ct);
            if(result > 0)
            {
                return _mapper.Map<ClinicDTO>(clinic);
            }
            return null!;
        }

        public async Task<int> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _repo.GetTbyIdAsync(id,false, ct);
            if (clinic is null)
                return 0;
            var result = await _repo.DeleteAsync(clinic, ct);
            if (result == 0)
                return 0;
            return 1;
        }

        public async Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct = default)
        {
            var clinics = await _repo.GetAllTsAsync(ct);
            if (clinics is null)
                return null!;
            return _mapper.Map<IEnumerable<ClinicDTO>>(clinics);

        }

        public async Task<ClinicDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _repo.GetTbyIdAsync(id, false, ct);
            if (clinic is null)
                return null;
            return _mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<int> UpdateClinicAsync(int id, UpdateClinicDTO clinicDTO, CancellationToken ct = default)
        {
            var clinic = await _repo.GetTbyIdAsync(id, true, ct);
            if (clinic is null)
                return 0;

            var nameExists = await _repo.AnyAsync(c => c.Id != id && c.Name == clinicDTO.Name, ct);
            if (nameExists)
                return 0;

            _mapper.Map(clinicDTO, clinic);
            var result = await _repo.SaveChangesAsync(ct);
            if(result > 0)
            {
                return 1;
            }
            return 0;
        }

        public async Task<int> UpdateClinicStatusAsync(int id, UpdateClinicStatusDTO statusDTO, CancellationToken ct = default)
        {
            var clinic = await _repo.GetTbyIdAsync(id, true, ct);
            if (clinic is not null)
            {
                clinic.IsActive = statusDTO.Status;
                var result = await _repo.SaveChangesAsync(ct);
                return result;
            }
            return 0;
        }
    }
}
