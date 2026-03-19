using System;
using BetApi.Data;
using Microsoft.EntityFrameworkCore;
using BetApi.Models;

namespace BetApi.Services.Pro
{
    public class ProjectService : IProjectService
    {
        private readonly DevDbContext _context;
        public ProjectService(DevDbContext context)
        {
            _context = context;
        }


        public async Task<bool> Exists(int id)
        {
            return await _context.Projects.AnyAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            return await _context.Projects.FirstAsync(p => p.Id == id);
        }

        public async Task AddAsync(Project entity)
        {
            _context.Projects.Add(entity);
             await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project entity)
        {
            _context.Projects.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.Projects.FirstAsync(p => p.Id == id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}
