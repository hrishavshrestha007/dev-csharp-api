using System;
using BetApi.Services.Shared;
using BetApi.Models;

namespace BetApi.Services.Pro
{
    public interface IProjectService : ICrudService<Project, int>
    {
            Task DeleteAsync(int id);
            public Task<bool> Exists(int id);
    }
}
