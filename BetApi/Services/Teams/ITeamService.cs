using System;
using BetApi.Models;
using BetApi.Services.Shared;

namespace BetApi.Services.Teams
{
    public interface ITeamService : ICrudService<Team, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
