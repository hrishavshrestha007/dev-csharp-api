using BetApi.Models;
using Microsoft.AspNetCore.Mvc;
using BetApi.Services.ProType;
using Microsoft.AspNetCore.Authorization;

namespace BetApi.Controllers
{
    [Route("api/projecttype")]
    [ApiController]
    [Authorize]
    public class ProTypeController : ControllerBase
    {
        private readonly IProTypeService _projectTypeService;
        public ProTypeController(IProTypeService service)
        {
            _projectTypeService = service;
        }

        /// <summary>
        /// Get all project types
        /// </summary>
        /// <returns> Return 200 OK with a list of project types</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<ProjectType>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _projectTypeService.GetAllAsync();
            return Ok(projects);
        }

        /// <summary>
        /// Get a project type by ID
        /// </summary>
        /// <returns>The project type if found 200, or not found if not found</returns>

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ProjectType), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _projectTypeService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        /// <summary>
        /// Add a new project type
        /// </summary>
        /// <returns> The created project type with status code 201</returns>

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ProjectType), StatusCodes.Status201Created)]

        public async Task<IActionResult> Add(ProjectType projectType)
        {
            await _projectTypeService.AddAsync(projectType);
            return CreatedAtAction(nameof(GetProject), new { id = projectType.Id }, projectType);
        }

        /// <summary>
        /// Update a project type
        /// </summary>
        /// <returns>The updated project type if found 200, or not found if not found</returns>

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ProjectType), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, ProjectType projectType)
        {
            if (id != projectType.Id)
            {
                return BadRequest();
            }

            await _projectTypeService.UpdateAsync(projectType);
            return Ok(projectType);
        }

        /// <summary>
        /// Delete a project type by ID
        /// </summary>
        /// <returns> The deleted project type if found 200, or not found if not found</returns>

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ProjectType), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _projectTypeService.Exists(id);
            if (!exists)
            {
                return NotFound();
            }

            await _projectTypeService.DeleteAsync(id);
            return Ok(exists);
        }
    }
}
