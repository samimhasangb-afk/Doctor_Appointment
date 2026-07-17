using Microsoft.EntityFrameworkCore;
using HosceDoctor_Appointment.Data;
using HosceDoctor_Appointment.Models.Entities;
using HosceDoctor_Appointment.Models.DTOs.Doctor;
using HosceDoctor_Appointment.Services.Interfaces;
using Doctor_Appointment.Model.Doctor;

namespace HosceDoctor_Appointment.Services.Implementations
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _context;

        public DoctorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DoctorResponseDto>> GetAllDoctorsAsync()
        {
            var doctors = await _context.Doctors
                .Include(d => d.User)
                .Where(d => d.User.IsActive)
                .ToListAsync();

            return doctors.Select(d => MapToDto(d));
        }

        public async Task<DoctorResponseDto> GetDoctorByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                throw new KeyNotFoundException($"Doctor with ID {id} not found");

            return MapToDto(doctor);
        }

        public async Task<DoctorResponseDto> GetDoctorByUserIdAsync(int userId)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                throw new KeyNotFoundException($"Doctor with User ID {userId} not found");

            return MapToDto(doctor);
        }

        public async Task<DoctorResponseDto> CreateDoctorAsync(DoctorCreateDto doctorDto)
        {
            // Check if user exists and is a doctor
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == doctorDto.UserId && u.IsActive);

            if (user == null)
                throw new KeyNotFoundException("User not found or inactive");

            if (user.Role != Constants.Roles.Doctor)
                throw new InvalidOperationException("User is not a doctor");

            // Check if doctor already exists
            var existingDoctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == doctorDto.UserId);

            if (existingDoctor != null)
                throw new InvalidOperationException("Doctor profile already exists for this user");

            var doctor = new Doctor
            {
                UserId = doctorDto.UserId,
                Specialization = doctorDto.Specialization,
                Qualifications = doctorDto.Qualifications,
                Experience = doctorDto.Experience,
                ClinicAddress = doctorDto.ClinicAddress,
                ConsultationFee = doctorDto.ConsultationFee,
                CreatedAt = DateTime.UtcNow
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return MapToDto(doctor);
        }

        public async Task<DoctorResponseDto> UpdateDoctorAsync(int id, DoctorUpdateDto doctorDto)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                throw new KeyNotFoundException($"Doctor with ID {id} not found");

            doctor.Specialization = doctorDto.Specialization;
            doctor.Qualifications = doctorDto.Qualifications;
            doctor.Experience = doctorDto.Experience;
            doctor.ClinicAddress = doctorDto.ClinicAddress;
            doctor.ConsultationFee = doctorDto.ConsultationFee;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(doctor);
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                throw new KeyNotFoundException($"Doctor with ID {id} not found");

            // Soft delete - deactivate user instead of hard delete
            doctor.User.IsActive = false;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<DoctorResponseDto>> GetDoctorsBySpecializationAsync(string specialization)
        {
            var doctors = await _context.Doctors
                .Include(d => d.User)
                .Where(d => d.Specialization.Contains(specialization) && d.User.IsActive)
                .ToListAsync();

            return doctors.Select(d => MapToDto(d));
        }

        private DoctorResponseDto MapToDto(Doctor doctor)
        {
            return new DoctorResponseDto
            {
                Id = doctor.Id,
                UserId = doctor.UserId,
                Specialization = doctor.Specialization,
                Qualifications = doctor.Qualifications,
                Experience = doctor.Experience,
                ClinicAddress = doctor.ClinicAddress,
                ConsultationFee = doctor.ConsultationFee,
                FullName = doctor.User.FullName,
                Email = doctor.User.Email,
                PhoneNumber = doctor.User.PhoneNumber,
                CreatedAt = doctor.CreatedAt
            };
        }
    }
}