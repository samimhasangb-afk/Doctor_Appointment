using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HosceDoctor_Appointment.Constants;
using HosceDoctor_Appointment.Models.DTOs.Patient;
using HosceDoctor_Appointment.Services.Interfaces;
using Doctor_Appointment.Model.Patient;

namespace HosceDoctor_Appointment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor}")]
        public async Task<IActionResult> GetAllPatients()
        {
            try
            {
                var patients = await _patientService.GetAllPatientsAsync();
                return Ok(new { success = true, data = patients });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor},{Roles.Patient}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            try
            {
                var patient = await _patientService.GetPatientByIdAsync(id);
                return Ok(new { success = true, data = patient });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Doctor},{Roles.Patient}")]
        public async Task<IActionResult> GetPatientByUserId(int userId)
        {
            try
            {
                var patient = await _patientService.GetPatientByUserIdAsync(userId);
                return Ok(new { success = true, data = patient });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> CreatePatient([FromBody] PatientCreateDto patientDto)
        {
            try
            {
                var patient = await _patientService.CreatePatientAsync(patientDto);
                return CreatedAtAction(nameof(GetPatientById), new { id = patient.Id }, new { success = true, data = patient });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Patient}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] PatientUpdateDto patientDto)
        {
            try
            {
                var patient = await _patientService.UpdatePatientAsync(id, patientDto);
                return Ok(new { success = true, data = patient });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeletePatient(int id)
        {
            try
            {
                var result = await _patientService.DeletePatientAsync(id);
                return Ok(new { success = result, message = "Patient deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}