using System.Data;
using HospitalEFDatabaseFirst.DTOs.Bed;
using HospitalEFDatabaseFirst.Exceptions;
using HospitalEFDatabaseFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalEFDatabaseFirst.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController(IPatientsService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromQuery] string? search)
    {
        return Ok(await service.GetAllAsync(search));
    }
    
    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AddNewAsync(string pesel, [FromBody] CreateBedAssign dto)
    {
        try
        {
            await service.AddBedAssignAsync(pesel, dto);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    
    
}