using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [Route("api/clinics")]
    [ApiController]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDTO>>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicService.GetAllClinicsAsync(ct);
            return Ok(clinics);
                
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDTO>> GetById(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicService.GetClinicByIdAsync(id, ct);
            if (clinic is not null)
                return Ok(clinic);
            return NotFound();
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateClinicDTO>> AddClinic(CreateClinicDTO clinicDTO, CancellationToken ct = default)
        {
            var clinic = await _clinicService.CreateClinicAsync(clinicDTO, ct);
            if (clinic is null)
                return BadRequest("A Clinic with the same name already Exists");

            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateClinicAsync(int id ,UpdateClinicDTO updateClinic, CancellationToken ct = default)
        {
            var result = await _clinicService.UpdateClinicAsync(id, updateClinic, ct);
            if(result != 0)
            {
                return NoContent();
            }
            return NotFound("This clinic already exists or its id is not found");
        }
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateClinicStatusAsync(int id, UpdateClinicStatusDTO clinicStatusDTO, CancellationToken ct = default)
        {
            var result = await _clinicService.UpdateClinicStatusAsync(id, clinicStatusDTO, ct);
            if (result != 0)
            {
                return NoContent();
            }
            return NotFound();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var result = await _clinicService.DeleteClinicAsync(id, ct);
            if (result != 0)
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}
