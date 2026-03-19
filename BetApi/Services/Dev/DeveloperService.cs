using System;
using BetApi.Data;
using Microsoft.EntityFrameworkCore;
using BetApi.Models;

namespace BetApi.Services.Dev
{
    public class DeveloperService : IDeveloperService
    {
        private readonly DevDbContext _context;
        public DeveloperService(DevDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Exists(int id)
        {
            return await _context.Developers.AnyAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Developer>> GetAllAsync()
        {
            return await _context.Developers.ToListAsync();
        }

        public async Task<Developer> GetByIdAsync(int id)
        {
            return await _context.Developers.FirstAsync(d => d.Id == id);
        }

        public async Task AddAsync(Developer entity)
        {
            _context.Developers.Add(entity);
            await _context.SaveChangesAsync();
        }
        

        public async Task UpdateAsync(Developer entity)
        {
            _context.Developers.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var developer = await _context.Developers.FirstAsync(d => d.Id == id);
            if (developer != null)
            {
                _context.Developers.Remove(developer);
                await _context.SaveChangesAsync();
            }
        }
    }
}
