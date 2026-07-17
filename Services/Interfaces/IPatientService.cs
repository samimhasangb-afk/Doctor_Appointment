using Doctor_Appointment.Model.Patient;
using HosceDoctor_Appointment.Models.DTOs.Patient;

namespace HosceDoctor_Appointment.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync();
        Task<PatientResponseDto> GetPatientByIdAsync(int id);
        Task<PatientResponseDto> GetPatientByUserIdAsync(int userId);
        Task<PatientResponseDto> CreatePatientAsync(PatientCreateDto patientDto);
        Task<PatientResponseDto> UpdatePatientAsync(int id, PatientUpdateDto patientDto);
        Task<bool> DeletePatientAsync(int id);
    }
}