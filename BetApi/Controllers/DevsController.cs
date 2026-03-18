using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DevApi.Services.Dev;
using DevApi.Models;

namespace DevApi.Controllers
{
    [Route("api/dev")]
    [ApiController]
    public class DevsController : ControllerBase
    {
        private readonly IDeveloperService _devservice;
        public DevsController(IDeveloperService service)
        {
            _devservice = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDevelopers()
        {
            var developers = await _devservice.GetAllAsync();
            return Ok(developers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeveloper(int id)
        {
            var developer = await _devservice.GetByIdAsync(id);
            if (developer == null)
            {
                return NotFound();
            }
            return Ok(developer);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Developer developer)
        {
            await _devservice.AddAsync(developer);
            return CreatedAtAction(nameof(GetDeveloper), new { id = developer.Id }, developer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Developer developer)
        {
            if (id != developer.Id)
            {
                return BadRequest();
            }

            await _devservice.UpdateAsync(developer);
            return Ok(developer);
        }

        [HttpDelete("{id}")]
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
