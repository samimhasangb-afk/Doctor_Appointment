using Doctor_Appointment.Model.Doctor;
using HosceDoctor_Appointment.Models.DTOs.Doctor;

namespace HosceDoctor_Appointment.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorResponseDto>> GetAllDoctorsAsync();
        Task<DoctorResponseDto> GetDoctorByIdAsync(int id);
        Task<DoctorResponseDto> GetDoctorByUserIdAsync(int userId);
        Task<DoctorResponseDto> CreateDoctorAsync(DoctorCreateDto doctorDto);
        Task<DoctorResponseDto> UpdateDoctorAsync(int id, DoctorUpdateDto doctorDto);
        Task<bool> DeleteDoctorAsync(int id);
        Task<IEnumerable<DoctorResponseDto>> GetDoctorsBySpecializationAsync(string specialization);
    }
}