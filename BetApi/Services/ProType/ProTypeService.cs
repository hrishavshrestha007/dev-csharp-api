using System;
using DevApi.Data;
using DevApi.Models;
using Microsoft.EntityFrameworkCore;


namespace DevApi.Services.ProType
{
    public class ProTypeService : IProTypeService
    {
        private readonly DevDbContext _context;
        public ProTypeService(DevDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Exists(int id)
        {
            return await _context.ProjectTypes.AnyAsync(pt => pt.Id == id);
        }

        public async Task<IEnumerable<ProjectType>> GetAllAsync()
        {
            return await _context.ProjectTypes.ToListAsync();
        }

        public async Task<ProjectType> GetByIdAsync(int id)
        {
            return await _context.ProjectTypes.FirstAsync(pt => pt.Id == id);
        }

        public async Task AddAsync(ProjectType entity)
        {
            _context.ProjectTypes.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProjectType entity)
        {
            _context.ProjectTypes.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var projectType = await _context.ProjectTypes.FirstAsync(pt => pt.Id == id);
            if(projectType != null)
            {
                _context.ProjectTypes.Remove(projectType);
                await _context.SaveChangesAsync();
            }
        }
    }

        
}
