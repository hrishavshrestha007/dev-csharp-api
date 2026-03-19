using BetApi.Models;
using Microsoft.AspNetCore.Mvc;
using BetApi.Services.ProType;

namespace BetApi.Controllers
{
    [Route("api/projecttype")]
    [ApiController]
    public class ProTypeController : ControllerBase
    {
        private readonly IProTypeService _projectTypeService;
        public ProTypeController(IProTypeService service)
        {
            _projectTypeService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProjects()
        {
            var projects = await _projectTypeService.GetAllAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await _projectTypeService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ProjectType projectType)
        {
            await _projectTypeService.AddAsync(projectType);
            return CreatedAtAction(nameof(GetProject), new { id = projectType.Id }, projectType);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProjectType projectType)
        {
            if (id != projectType.Id)
            {
                return BadRequest();
            }

            await _projectTypeService.UpdateAsync(projectType);
            return Ok(projectType);
        }

        [HttpDelete("{id}")]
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
