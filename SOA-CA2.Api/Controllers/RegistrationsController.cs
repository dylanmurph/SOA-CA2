using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SOA_CA2.Api.Services.Registrations;
using SOA_CA2.Shared.DTOs.Registrations;
using SOA_CA2.Shared.Enums;
using System.Security.Claims;

namespace SOA_CA2.Api.Controllers;

[Route("api/v1")]
[ApiController]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _service;

    public RegistrationsController(IRegistrationService service)
    {
        _service = service;
    }

    // GET: api/v1/tournaments/5/registrations
    [HttpGet("tournaments/{tournamentId:int}/registrations")]
    public async Task<ActionResult<List<RegistrationDTO>>> GetForTournament(int tournamentId)
    {
        return Ok(await _service.GetForTournamentAsync(tournamentId));
    }

    // GET: api/v1/registrations/5
    [HttpGet("registrations/{id:int}")]
    public async Task<ActionResult<RegistrationDTO>> GetRegistration(int id)
    {
        var registration = await _service.GetByIdAsync(id);
        if (registration == null)
        {
            return NotFound();
        }

        return Ok(registration);
    }

    // GET: api/v1/registrations/me
    [Authorize]
    [HttpGet("registrations/me")]
    public async Task<ActionResult<List<RegistrationDTO>>> GetMine()
    {
        return Ok(await _service.GetForPlayerAsync(GetPlayerId()));
    }

    // POST: api/v1/tournaments/5/registrations
    [Authorize]
    [HttpPost("tournaments/{tournamentId:int}/registrations")]
    public async Task<ActionResult<RegistrationDTO>> Join(int tournamentId)
    {
        var (error, registration) = await _service.JoinAsync(tournamentId, GetPlayerId());

        if (error == null)
        {
            return CreatedAtAction(nameof(GetRegistration), new { id = registration!.Id }, registration);
        }

        if (error == "Tournament not found.")
        {
            return NotFound(error);
        }

        return Conflict(error);
    }

    // DELETE: api/v1/registrations/5
    [Authorize]
    [HttpDelete("registrations/{id:int}")]
    public async Task<IActionResult> Withdraw(int id)
    {
        var error = await _service.WithdrawAsync(id, GetPlayerId(), User.IsInRole(nameof(PlayerRole.Admin)));

        if (error == null)
        {
            return NoContent();
        }

        if (error == "Registration not found.")
        {
            return NotFound(error);
        }

        if (error == "Forbidden")
        {
            return Forbid();
        }

        return Conflict(error);
    }

    private int GetPlayerId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}