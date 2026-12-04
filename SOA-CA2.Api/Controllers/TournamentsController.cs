using Microsoft.AspNetCore.Mvc;
using SOA_CA2.Api.Services.Tournaments;
using SOA_CA2.Shared.DTOs.Tournaments;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SOA_CA2.Shared.Enums;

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
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TournamentDTO>> CreateTournament(CreateTournamentDTO dto)
    {
        var created = await _service.CreateAsync(dto, GetPlayerId());
        if (created == null)
        {
            return BadRequest("The game does not exist.");
        }

        return CreatedAtAction(nameof(GetTournament), new { id = created.Id }, created);
    }

    // PUT: api/v1/tournaments/5
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTournament(int id, UpdateTournamentDTO dto)
    {
        var result = await _service.UpdateAsync(id, dto, GetPlayerId(), User.IsInRole(nameof(PlayerRole.Admin)));

        return result switch
        {
            TournamentUpdateResult.NotFound => NotFound(),
            TournamentUpdateResult.Forbidden => Forbid(),
            _ => NoContent()
        };
    }

    private int GetPlayerId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}