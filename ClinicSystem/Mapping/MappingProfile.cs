using AutoMapper;
using ClinicSystem.Data.Entities;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.DTOs.Doctor;

namespace ClinicSystem.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            clinicMapping();
            DoctorMapping();
        }

        private void clinicMapping()
        {
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<UpdateClinicDTO, Clinic>();
            CreateMap<UpdateClinicStatusDTO, Clinic>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status));
            CreateMap<CreateClinicDTO, Clinic>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status));
        }

        private void DoctorMapping()
        {
            CreateMap<Doctor, DoctorDTO>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()))
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

            CreateMap<CreateDoctorDTO, Doctor>();
            CreateMap<UpdateDoctorDTO, Doctor>();
        }
    }
}
