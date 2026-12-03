using Microsoft.AspNetCore.Mvc;
using SOA_CA2.Api.Services.Tournaments;
using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Api.Controllers;

[Route("api/v1/tournaments")]
[ApiController]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService _service;

    public TournamentsController(ITournamentService service)
    {
        _service = service;
    }

    // GET: api/v1/tournaments
    [HttpGet]
    public async Task<ActionResult<List<TournamentDTO>>> GetTournaments()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET: api/v1/tournaments/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TournamentDTO>> GetTournament(int id)
    {
        var tournament = await _service.GetByIdAsync(id);
        if (tournament == null)
        {
            return NotFound();
        }

        return Ok(tournament);
    }

    // POST: api/v1/tournaments
    [HttpPost]
    public async Task<ActionResult<TournamentDTO>> CreateTournament(CreateTournamentDTO dto)
    {
        var created = await _service.CreateAsync(dto);
        if (created == null)
        {
            return BadRequest("The game or organiser does not exist.");
        }

        return CreatedAtAction(nameof(GetTournament), new { id = created.Id }, created);
    }

    // PUT: api/v1/tournaments/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTournament(int id, UpdateTournamentDTO dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}