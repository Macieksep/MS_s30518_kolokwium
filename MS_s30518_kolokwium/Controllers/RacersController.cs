using Microsoft.AspNetCore.Mvc;
using MS_s30518_kolokwium.Exceptions;
using MS_s30518_kolokwium.Services;

namespace MS_s30518_kolokwium.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RacersController : ControllerBase
{
    private readonly IDbService _dbService;

    public RacersController(IDbService dbService)
    {
        _dbService = dbService;
    }
    
    [HttpGet("{id}/participations")]
    public async Task<IActionResult> GetParticipations(int id)
    {
        try
        {
            var participations = await _dbService.GetRacerParticipations(id);
            return Ok(participations);
        }
        catch (NotFoundException e)
        {
            return NotFound();
        }
    }
    
}