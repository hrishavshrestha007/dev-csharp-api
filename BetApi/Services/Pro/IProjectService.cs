using System;
using DevApi.Services.Shared;
using DevApi.Models;

namespace DevApi.Services.Pro
{
    public interface IProjectService : ICrudService<Project, int>
    {
            Task DeleteAsync(int id);
            public Task<bool> Exists(int id);
    }
}
