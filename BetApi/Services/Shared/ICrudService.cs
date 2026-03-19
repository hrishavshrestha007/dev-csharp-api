using System;

namespace BetApi.Services.Shared
{
    public interface ICrudService<T,ID>
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T> GetByIdAsync(ID id);

        public Task AddAsync(T entity);

        public Task UpdateAsync(T entity);

        public Task DeleteAsync(ID id);
    }
}
