using System;
using DevApi.Models;
using DevApi.Services.Shared;

namespace DevApi.Services.Teams
{
    public interface ITeamService : ICrudService<Team, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
