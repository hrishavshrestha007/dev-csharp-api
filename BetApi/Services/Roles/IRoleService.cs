using System;
using BetApi.Models;
using BetApi.Services.Shared;

namespace BetApi.Services.Roles
{
    public interface IRoleService : ICrudService<Role, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
