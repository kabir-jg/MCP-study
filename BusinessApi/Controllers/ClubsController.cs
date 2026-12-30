using BusinessApi.DTOs.Clubs;
using BusinessApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BusinessApi.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubsController : ControllerBase
{
    private readonly IClubService _clubService;

    public ClubsController(IClubService clubService)
    {
        _clubService = clubService;
    }
    
    // Create a new Club
    [HttpPost]
    public IActionResult Create([FromBody] ClubRequest clubRequest)
    {
        var createdClub = _clubService.Create(clubRequest);
        return CreatedAtAction(nameof(GetById), new { id = createdClub.Id }, createdClub);
    }
    
    // Get Club by ID
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var club = _clubService.GetById(id);
        if (club is null)
        {
            return NotFound(new
            {
                message = $"Club with ID {id} not found."
            });
        }

        return Ok(club);
    }
    
    // Search Club by Name
    [HttpGet("search")]
    public IActionResult GetByName([FromQuery] string name)
    {
        var club = _clubService.GetByName(name);
        if (club is null)
        {
            return NotFound(new
            {
                message = $"Club with name '{name}' not found."
            });
        }

        return Ok(club);
    }
}