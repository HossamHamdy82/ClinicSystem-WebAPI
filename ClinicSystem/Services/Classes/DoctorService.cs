using AutoMapper;
using ClinicSystem.Data.Entities;
using ClinicSystem.DTOs.Doctor;
using ClinicSystem.Repos.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepo _doctorRepo;
    private readonly IGenericRepo<Clinic> _clinicRepo;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepo doctorRepo, IGenericRepo<Clinic> clinicRepo, IMapper mapper)
    {
        _doctorRepo = doctorRepo;
        _clinicRepo = clinicRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepo.GetAllDoctorsWithDetailsAsync(ct);
        return _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
    }

    public async Task<DoctorDTO?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepo.GetDoctorDetailsByIdAsync(id, false, ct);
        return doctor is null ? null : _mapper.Map<DoctorDTO>(doctor);
    }

    public async Task<DoctorDTO?> CreateDoctorAsync(CreateDoctorDTO dto, CancellationToken ct = default)
    {
        if (await _clinicRepo.GetTbyIdAsync(dto.ClinicId, false, ct) is null ||
            await _doctorRepo.AnyAsync(d => d.Email == dto.Email || d.Phone == dto.Phone, ct))
        {
            return null;
        }

        var doctor = _mapper.Map<Doctor>(dto);
        var rows = await _doctorRepo.CreateTAsync(doctor, ct);
        return rows > 0 ? _mapper.Map<DoctorDTO>(doctor) : null;
    }

    public async Task<int> UpdateDoctorAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default)
    {
        var doctor = await _doctorRepo.GetTbyIdAsync(id, true, ct);
        if (doctor is null || await _clinicRepo.GetTbyIdAsync(dto.ClinicId, false, ct) is null ||
            await _doctorRepo.AnyAsync(d => d.Id != id && (d.Email == dto.Email || d.Phone == dto.Phone), ct))
        {
            return 0;
        }
        _mapper.Map(dto, doctor);
        return await _doctorRepo.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteDoctorAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepo.GetTbyIdAsync(id, true, ct);
        return doctor is null ? 0 : await _doctorRepo.DeleteAsync(doctor, ct);
    }
}