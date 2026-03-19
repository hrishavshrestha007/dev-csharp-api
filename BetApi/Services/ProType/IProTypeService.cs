using System;
using BetApi.Services.Shared;
using BetApi.Models;

namespace BetApi.Services.ProType
{
    public interface IProTypeService : ICrudService<ProjectType, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);

    }
}
