using System;
using BetApi.Models;
using BetApi.Services.Shared;

namespace BetApi.Services.Dev
{
    public interface IDeveloperService : ICrudService<Developer, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
