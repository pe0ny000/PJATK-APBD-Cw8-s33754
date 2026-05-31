using cwiczenie8.DTOs;
using cwiczenie8.DTOs.task2;
using cwiczenie8.Exceptions;
using cwiczenie8.Models;
using cwiczenie8.Service;


namespace cwiczenie8.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var patients = await _patientService.GetPatientsAsync(search);
        return Ok(patients);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(string pesel, [FromBody] BedAssignmentRequestDto request)
    {
        try
        {
            var result = await _patientService.AssignBedAsync(pesel, request);
            return Created($"api/patients/{pesel}/bedassignments/{result.Id}", result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ConflictException ex)
        {
            return Conflict(ex.Message);
        }
        catch (BadRequestException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
