using System;
using DevApi.Data;
using DevApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DevApi.Services.Teams
{
    public class TeamService : ITeamService
    {
        private readonly DevDbContext _context;
        public TeamService(DevDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Exists(int id)
        {
            return await _context.Teams.AnyAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Team>> GetAllAsync()
        {
            return await _context.Teams.ToListAsync();
        }

        public async Task<Team> GetByIdAsync(int id)
        {
            return await _context.Teams.FirstAsync(t => t.Id == id);
        }

        public async Task AddAsync(Team entity)
        {
            _context.Teams.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Team entity)
        {
            _context.Teams.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var team = await _context.Teams.FirstAsync(t => t.Id == id);
            if(team != null)
            {
                _context.Teams.Remove(team);
                await _context.SaveChangesAsync();
            }
        }
    }
}
