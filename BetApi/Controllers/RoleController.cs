using BetApi.Models;
using BetApi.Services.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BetApi.Controllers
{
    [Route("api/roles")]
    [ApiController]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService service)
        {
            _roleService = service;
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        /// <returns></returns>

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<Role>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        /// <summary>
        /// Get a role by ID
        /// </summary>
        /// <returns>The role if found 200, or not found if not found</returns>

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Role), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }

        /// <summary>
        /// Add a new role
        /// </summary>
        /// <returns> The created role with status code 201</returns>

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Role), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add(Role role)
        {
            await _roleService.AddAsync(role);
            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
        }

        /// <summary>
        /// Update a role
        /// </summary>
        /// <returns>The updated role if found 200, or not found if not found</returns>

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Role), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, Role role)
        {
            if (id != role.Id)
            {
                return BadRequest();
            }
            await _roleService.UpdateAsync(role);
            return Ok(role);
        }

        /// <summary>
        /// Delete a role by ID
        /// </summary>
        ///  <returns> The deleted role if found 200, or not found if not found</returns>

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(Role), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _roleService.Exists(id);
            if (!exists)
            {
                return NotFound();
            }
            await _roleService.DeleteAsync(id);
            return Ok(exists);
        }
    }
}
