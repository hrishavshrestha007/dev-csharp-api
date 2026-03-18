using System;
using DevApi.Models;
using DevApi.Services.Shared;

namespace DevApi.Services.Dev
{
    public interface IDeveloperService : ICrudService<Developer, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
