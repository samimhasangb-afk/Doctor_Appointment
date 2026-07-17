using System.ComponentModel.DataAnnotations;

namespace HosceDoctor_Appointment.Models.DTOs.Appointment
{
    public class AppointmentCreateDto
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        public string Symptoms { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}