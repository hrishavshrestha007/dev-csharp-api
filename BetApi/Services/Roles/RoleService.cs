using System;
using DevApi.Models;
using Microsoft.EntityFrameworkCore;
using DevApi.Data;

namespace DevApi.Services.Roles
{
    public class RoleService : IRoleService
    {
        private readonly DevDbContext _context;
        public RoleService(DevDbContext context)
        {
            _context = context;
        }
        
        public Task<bool> Exists(int id)
        {
            return _context.Roles.AnyAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Role> GetByIdAsync(int id)
        {
            return await _context.Roles.FirstAsync(r => r.Id == id);
        }

        public async Task AddAsync(Role entity)
        {
            _context.Roles.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role entity)
        {
            _context.Roles.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _context.Roles.FirstAsync(r => r.Id == id);
            if (role != null)
            {
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
            }
        }
    }
}
