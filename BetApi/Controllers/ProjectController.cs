using BetApi.Models;
using BetApi.Services.Pro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BetApi.Controllers
{
    [Route("api/project")] 
    [ApiController]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectController(IProjectService service)
        {
            _projectService = service;
        }

        /// <summary>
        /// Get all projects
        /// </summary>
        /// <returns> Return 200 OK with a list of projects</returns>

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<Project>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _projectService.GetAllAsync();
            return Ok(projects);
        }

        /// <summary>
        /// Get a project by ID
        /// </summary>
        /// <returns>The project if found 200, or not found if not found</returns>

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Project), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        /// <summary>
        /// Add a new project   
        /// </summary>
        /// <returns> The created retuen statuscode 201 </returns>

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Project), StatusCodes.Status201Created)]

        public async Task<IActionResult> Add(Project project)
        {
            await _projectService.AddAsync(project);
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
        }

        /// <summary>
        /// Update a project    
        /// </summary>
        /// <returns>The updated project if found 200, or not found if not found</returns>

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Project), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(int id, Project project)
        {
            if (id != project.Id)
            {
                return BadRequest();
            }

            await _projectService.UpdateAsync(project);
            return Ok(project);
        }

        /// <summary>
        /// Delete a project by ID
        /// </summary>
        /// <returns> The deleted project if found 200, or not found if not found</returns>

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _projectService.Exists(id);
            if (!exists)
            {
                return NotFound();
            }

            await _projectService.DeleteAsync(id);
            return Ok(exists);
        }
    }
}
