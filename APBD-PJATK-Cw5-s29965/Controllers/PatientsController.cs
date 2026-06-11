using Microsoft.AspNetCore.Mvc;
using APBD_PJATK_Cw5_s29965.DTOs;
using APBD_PJATK_Cw5_s29965.Services;

namespace APBD_PJATK_Cw5_s29965.Controllers;

[ApiController]
[Route("api/[controller]")]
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
        var patients = await _patientService.GetPatients(search);
        return Ok(patients);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> CreateBedAssignment(
        [FromRoute] string pesel,
        [FromBody] CreateBedAssignmentRequestDto dto)
    {
        try
        {
            var response = await _patientService.CreateBedAssignment(pesel, dto);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", detail = ex.Message });
        }
    }
}
