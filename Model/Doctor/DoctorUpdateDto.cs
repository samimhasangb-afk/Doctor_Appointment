namespace HosceDoctor_Appointment.Models.DTOs.Doctor
{
    public class DoctorUpdateDto
    {
        public string Specialization { get; set; } = string.Empty;
        public string Qualifications { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string ClinicAddress { get; set; } = string.Empty;
        public string ConsultationFee { get; set; } = string.Empty;
    }
}