using System;
using DevApi.Services.Shared;
using DevApi.Models;

namespace DevApi.Services.ProType
{
    public interface IProTypeService : ICrudService<ProjectType, int>
    {
        Task DeleteAsync(int id);
        public Task<bool> Exists(int id);

    }
}
