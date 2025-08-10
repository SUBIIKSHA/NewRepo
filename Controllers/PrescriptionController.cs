using AmazeCareAPI.Models.DTOs;
using AmazeCareAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmazeCareAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        // POST: api/Prescription
        [HttpPost]
        public async Task<IActionResult> AddPrescription([FromBody] PrescriptionCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _prescriptionService.AddPrescriptionAsync(dto);
            return CreatedAtAction(nameof(GetByRecordId), new { recordId = result.RecordID }, result);
        }

        // GET: api/Prescription/record/5
        [HttpGet("record/{recordId}")]
        public async Task<IActionResult> GetByRecordId(int recordId)
        {
            var result = await _prescriptionService.GetPrescriptionsByRecordIdAsync(recordId);
            if (!result.Any())
                return NotFound($"No prescriptions found for record ID: {recordId}");

            return Ok(result);
        }
    }
}
