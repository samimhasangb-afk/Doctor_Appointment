using System.ComponentModel.DataAnnotations;

namespace HosceDoctor_Appointment.Models.DTOs.Doctor
{
    public class DoctorCreateDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public string Specialization { get; set; } = string.Empty;

        public string Qualifications { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string ClinicAddress { get; set; } = string.Empty;
        public string ConsultationFee { get; set; } = string.Empty;
    }
}