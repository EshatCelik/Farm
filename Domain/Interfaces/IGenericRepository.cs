using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T> CreateAsync(T entity,CancellationToken cancellationToken);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity); 
        Task<T>GetById(int id);
        Task<List<T>> GetAllAsync();
    }
}
