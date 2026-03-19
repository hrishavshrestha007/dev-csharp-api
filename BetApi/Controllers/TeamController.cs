using BetApi.Models;
using BetApi.Services.Teams;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BetApi.Controllers
{
    [Route("api/teams")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;
        public TeamController(ITeamService service)
        {
            _teamService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeams()
        {
            var teams = await _teamService.GetAllAsync();
            return Ok(teams);               
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeam(int id)
        {
            var team = await _teamService.GetByIdAsync(id);
            if (team == null)
            {
                return NotFound();
            }
            return Ok(team);        
        }

        [HttpPost]
        public async Task<IActionResult> Add(Team team)
        {
            await _teamService.AddAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Team team)
        {
            if (id != team.Id)
            {
                return BadRequest();
            }

            await _teamService.UpdateAsync(team);
            return Ok(team);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _teamService.Exists(id);
            if (!exists)
            {
                return NotFound();
            }

            await _teamService.DeleteAsync(id);
            return Ok(exists);
        }
    }
}
