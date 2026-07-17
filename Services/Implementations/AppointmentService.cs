using Microsoft.EntityFrameworkCore;
using HosceDoctor_Appointment.Data;
using HosceDoctor_Appointment.Models.Entities;
using HosceDoctor_Appointment.Models.DTOs.Appointment;
using HosceDoctor_Appointment.Services.Interfaces;
using Doctor_Appointment.Model.Appointment;

namespace HosceDoctor_Appointment.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .ToListAsync();

            return appointments.Select(a => MapToDto(a));
        }

        public async Task<AppointmentResponseDto> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                throw new KeyNotFoundException($"Appointment with ID {id} not found");

            return MapToDto(appointment);
        }

        public async Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByDoctorIdAsync(int doctorId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorId == doctorId)
                .ToListAsync();

            return appointments.Select(a => MapToDto(a));
        }

        public async Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.PatientId == patientId)
                .ToListAsync();

            return appointments.Select(a => MapToDto(a));
        }

        public async Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentCreateDto appointmentDto)
        {
            // Validate doctor exists
            var doctor = await _context.Doctors.FindAsync(appointmentDto.DoctorId);
            if (doctor == null)
                throw new KeyNotFoundException($"Doctor with ID {appointmentDto.DoctorId} not found");

            // Validate patient exists
            var patient = await _context.Patients.FindAsync(appointmentDto.PatientId);
            if (patient == null)
                throw new KeyNotFoundException($"Patient with ID {appointmentDto.PatientId} not found");

            // Check for conflicting appointments
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.DoctorId == appointmentDto.DoctorId &&
                                         a.AppointmentDate == appointmentDto.AppointmentDate &&
                                         a.Status != "Cancelled");

            if (existingAppointment != null)
                throw new InvalidOperationException("Doctor is not available at this time");

            var appointment = new Appointment
            {
                DoctorId = appointmentDto.DoctorId,
                PatientId = appointmentDto.PatientId,
                AppointmentDate = appointmentDto.AppointmentDate,
                Symptoms = appointmentDto.Symptoms,
                Status = "Pending",
                Notes = appointmentDto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return await GetAppointmentByIdAsync(appointment.Id);
        }

        public async Task<AppointmentResponseDto> UpdateAppointmentAsync(int id, AppointmentUpdateDto appointmentDto)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                throw new KeyNotFoundException($"Appointment with ID {id} not found");

            if (appointment.Status == "Completed" || appointment.Status == "Cancelled")
                throw new InvalidOperationException($"Cannot update a {appointment.Status.ToLower()} appointment");

            // Check for conflicting appointments if date changed
            if (appointment.AppointmentDate != appointmentDto.AppointmentDate)
            {
                var existingAppointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.DoctorId == appointment.DoctorId &&
                                             a.AppointmentDate == appointmentDto.AppointmentDate &&
                                             a.Status != "Cancelled" &&
                                             a.Id != id);

                if (existingAppointment != null)
                    throw new InvalidOperationException("Doctor is not available at this time");
            }

            appointment.AppointmentDate = appointmentDto.AppointmentDate;
            appointment.Symptoms = appointmentDto.Symptoms;
            appointment.Notes = appointmentDto.Notes;
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(appointment);
        }

        public async Task<bool> CancelAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                throw new KeyNotFoundException($"Appointment with ID {id} not found");

            if (appointment.Status == "Completed")
                throw new InvalidOperationException("Cannot cancel a completed appointment");

            appointment.Status = "Cancelled";
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConfirmAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                throw new KeyNotFoundException($"Appointment with ID {id} not found");

            if (appointment.Status != "Pending")
                throw new InvalidOperationException($"Cannot confirm a {appointment.Status.ToLower()} appointment");

            appointment.Status = "Confirmed";
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CompleteAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                throw new KeyNotFoundException($"Appointment with ID {id} not found");

            if (appointment.Status == "Completed")
                throw new InvalidOperationException("Appointment is already completed");

            if (appointment.Status == "Cancelled")
                throw new InvalidOperationException("Cannot complete a cancelled appointment");

            appointment.Status = "Completed";
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        private AppointmentResponseDto MapToDto(Appointment appointment)
        {
            return new AppointmentResponseDto
            {
                Id = appointment.Id,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor.User.FullName,
                DoctorSpecialization = appointment.Doctor.Specialization,
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient.User.FullName,
                AppointmentDate = appointment.AppointmentDate,
                Symptoms = appointment.Symptoms,
                Status = appointment.Status,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt
            };
        }
    }
}