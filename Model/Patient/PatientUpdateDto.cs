namespace HosceDoctor_Appointment.Models.DTOs.Patient
{
    public class PatientUpdateDto
    {
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
    }
}