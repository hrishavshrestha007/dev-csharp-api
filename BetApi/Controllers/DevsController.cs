using Microsoft.AspNetCore.Mvc;
using BetApi.Services.Dev;
using BetApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace BetApi.Controllers
{
    [Route("api/dev")]
    [ApiController]
    [Authorize]
    public class DevsController : ControllerBase
    {
        private readonly IDeveloperService _devservice;
        public DevsController(IDeveloperService service)
        {
            _devservice = service;
        }

        /// <summary>
        /// Get all developers
        /// </summary>
        /// <returns> Return 200 OK with a list of developers</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType( typeof(IEnumerable<Developer>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllDevelopers()
        {
            var developers = await _devservice.GetAllAsync();
            return Ok(developers);
        }

        /// <summary>
        /// Get a developer by ID
        /// </summary>
        /// <returns>The developer if found, or not found if not found</returns>

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType( typeof(Developer), StatusCodes.Status200OK)]
        [ProducesResponseType( StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDeveloper(int id)
        {
            var developer = await _devservice.GetByIdAsync(id);
            if (developer == null)
            {
                return NotFound();
            }
            return Ok(developer);
        }

        /// <summary>
        /// Add a new developer
        /// </summary>
        /// <returns>The created developer</returns>

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType( typeof(Developer), StatusCodes.Status201Created)]
        [ProducesResponseType( StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add(Developer developer)
        {
            await _devservice.AddAsync(developer);
            return CreatedAtAction(nameof(GetDeveloper), new { id = developer.Id }, developer);
        }

        /// <summary>
        /// Update an existing developer        
        /// </summary>
        /// <returns>The updated developer if found 200, or not found if not found</returns>
        

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType( typeof(Developer), StatusCodes.Status200OK)]
        [ProducesResponseType( StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, Developer developer)
        {
            if (id != developer.Id)
            {
                return BadRequest();
            }

            await _devservice.UpdateAsync(developer);
            return Ok(developer);
        }

        /// <summary>
        /// Delete a developer by ID
        /// </summary>
        /// <returns> The deleted developer if found 200, or not found if not found</returns>

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType( StatusCodes.Status200OK)]
        [ProducesResponseType( StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _devservice.Exists(id);
            if (!exists)
            {
                return NotFound();
            }

            await _devservice.DeleteAsync(id);
            return Ok(exists);
        }
    }
}
