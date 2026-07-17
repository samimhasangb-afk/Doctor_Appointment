using Doctor_Appointment.Model.Appointment;
using HosceDoctor_Appointment.Models.DTOs.Appointment;

namespace HosceDoctor_Appointment.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync();
        Task<AppointmentResponseDto> GetAppointmentByIdAsync(int id);
        Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByDoctorIdAsync(int doctorId);
        Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByPatientIdAsync(int patientId);
        Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentCreateDto appointmentDto);
        Task<AppointmentResponseDto> UpdateAppointmentAsync(int id, AppointmentUpdateDto appointmentDto);
        Task<bool> CancelAppointmentAsync(int id);
        Task<bool> ConfirmAppointmentAsync(int id);
        Task<bool> CompleteAppointmentAsync(int id);
    }
}