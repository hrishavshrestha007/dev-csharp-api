using BetApi.Models;
using BetApi.Services.Teams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BetApi.Controllers
{
    [Route("api/teams")]
    [ApiController]
    [Authorize]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;
        public TeamController(ITeamService service)
        {
            _teamService = service;
        }

        /// <summary>
        /// Get all teams
        /// </summary>
        /// <returns> Return 200 OK with a list of teams</returns>

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<Team>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTeams()
        {
            var teams = await _teamService.GetAllAsync();
            return Ok(teams);               
        }

        /// <summary>
        /// Get a team by ID
        /// </summary>
        /// <returns>The team if found, or not found if not found</returns>

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Team), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTeam(int id)
        {
            var team = await _teamService.GetByIdAsync(id);
            if (team == null)
            {
                return NotFound();
            }
            return Ok(team);        
        }

        /// <summary>
        /// Add a new team
        /// </summary>
        /// <returns> The created team with status code 201</returns>

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Team), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add(Team team)
        {
            await _teamService.AddAsync(team);
            return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team);
        }

        /// <summary>
        /// Update a team
        /// </summary>
        /// <returns>The updated team if found 200, or not found if not found</returns>

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Team), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Update(int id, Team team)
        {
            if (id != team.Id)
            {
                return BadRequest();
            }

            await _teamService.UpdateAsync(team);
            return Ok(team);
        }

        /// <summary>
        /// Delete a team by ID
        /// </summary>
        /// <returns> The deleted team if found 200, or not found if not found</returns>

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Team), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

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
