using ClinicSystem.DTOs.Doctor;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers;

[Route("api/doctors")]
[ApiController]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DoctorDTO>>> GetAll(CancellationToken ct)
        => Ok(await _doctorService.GetAllDoctorsAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDTO>> GetById(int id, CancellationToken ct)
    {
        var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<DoctorDTO>> Create(CreateDoctorDTO dto, CancellationToken ct)
    {
        var doctor = await _doctorService.CreateDoctorAsync(dto, ct);
        if (doctor is null)
            return BadRequest("The clinic must exist, and the doctor's email and phone must be unique.");

        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(int id, UpdateDoctorDTO dto, CancellationToken ct)
    {
        var rows = await _doctorService.UpdateDoctorAsync(id, dto, ct);
        return rows > 0 ? NoContent() : NotFound("Doctor or clinic not found, or email/phone is already in use.");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var rows = await _doctorService.DeleteDoctorAsync(id, ct);
        return rows > 0 ? NoContent() : NotFound();
    }
}