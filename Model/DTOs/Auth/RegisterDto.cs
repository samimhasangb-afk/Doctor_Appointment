using System.ComponentModel.DataAnnotations;

namespace HosceDoctor_Appointment.Models.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Patient"; // Patient or Doctor

        // Doctor specific fields (optional)
        public string? Specialization { get; set; }
        public string? Qualifications { get; set; }
        public string? Experience { get; set; }
        public string? ClinicAddress { get; set; }
        public string? ConsultationFee { get; set; }

        // Patient specific fields (optional)
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? BloodGroup { get; set; }
    }
}