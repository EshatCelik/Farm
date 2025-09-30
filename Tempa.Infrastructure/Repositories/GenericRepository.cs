using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tempa.Infrastructure.Persistence;

namespace Tempa.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly FarmDbContext _farmDbContext;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(FarmDbContext farmDbContext)
        {
            _farmDbContext = farmDbContext;
            _dbSet = farmDbContext.Set<T>();
        }
        public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken)
        {
            using (var tr = await _farmDbContext.Database.BeginTransactionAsync(cancellationToken))
            {
                try
                {

                    await _dbSet.AddAsync(entity);
                    _farmDbContext.SaveChanges();
                    await tr.CommitAsync(cancellationToken);

                    return entity;


                }
                catch (Exception)
                {
                    await tr.RollbackAsync(cancellationToken);

                }
                return null;
            }
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _farmDbContext.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetById(Guid id)
        {
            return await _dbSet.FindAsync(id);

        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _farmDbContext.SaveChangesAsync();
            return entity;
        }
    }
}
