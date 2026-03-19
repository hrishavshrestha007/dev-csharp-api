using System;
using DevApi.Models;
using DevApi.Services.Shared;

namespace DevApi.Services.Roles
{
    public interface IRoleService : ICrudService<Role, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);
    }
}
