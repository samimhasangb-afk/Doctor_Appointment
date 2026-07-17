using Microsoft.EntityFrameworkCore;
using HosceDoctor_Appointment.Data;
using HosceDoctor_Appointment.Models.Entities;
using HosceDoctor_Appointment.Models.DTOs.Patient;
using HosceDoctor_Appointment.Services.Interfaces;
using Doctor_Appointment.Model.Patient;

namespace HosceDoctor_Appointment.Services.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync()
        {
            var patients = await _context.Patients
                .Include(p => p.User)
                .Where(p => p.User.IsActive)
                .ToListAsync();

            return patients.Select(p => MapToDto(p));
        }

        public async Task<PatientResponseDto> GetPatientByIdAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                throw new KeyNotFoundException($"Patient with ID {id} not found");

            return MapToDto(patient);
        }

        public async Task<PatientResponseDto> GetPatientByUserIdAsync(int userId)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (patient == null)
                throw new KeyNotFoundException($"Patient with User ID {userId} not found");

            return MapToDto(patient);
        }

        public async Task<PatientResponseDto> CreatePatientAsync(PatientCreateDto patientDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == patientDto.UserId && u.IsActive);

            if (user == null)
                throw new KeyNotFoundException("User not found or inactive");

            if (user.Role != Constants.Roles.Patient)
                throw new InvalidOperationException("User is not a patient");

            var existingPatient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == patientDto.UserId);

            if (existingPatient != null)
                throw new InvalidOperationException("Patient profile already exists for this user");

            var patient = new Patient
            {
                UserId = patientDto.UserId,
                DateOfBirth = patientDto.DateOfBirth,
                Gender = patientDto.Gender,
                Address = patientDto.Address,
                BloodGroup = patientDto.BloodGroup,
                MedicalHistory = patientDto.MedicalHistory,
                CreatedAt = DateTime.UtcNow
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<PatientResponseDto> UpdatePatientAsync(int id, PatientUpdateDto patientDto)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                throw new KeyNotFoundException($"Patient with ID {id} not found");

            patient.DateOfBirth = patientDto.DateOfBirth;
            patient.Gender = patientDto.Gender;
            patient.Address = patientDto.Address;
            patient.BloodGroup = patientDto.BloodGroup;
            patient.MedicalHistory = patientDto.MedicalHistory;
            patient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                throw new KeyNotFoundException($"Patient with ID {id} not found");

            patient.User.IsActive = false;
            patient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        private PatientResponseDto MapToDto(Patient patient)
        {
            return new PatientResponseDto
            {
                Id = patient.Id,
                UserId = patient.UserId,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Address = patient.Address,
                BloodGroup = patient.BloodGroup,
                MedicalHistory = patient.MedicalHistory,
                FullName = patient.User.FullName,
                Email = patient.User.Email,
                PhoneNumber = patient.User.PhoneNumber,
                CreatedAt = patient.CreatedAt
            };
        }
    }
}