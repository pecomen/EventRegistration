using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Repository
{
    public class Repository<T>:IRepository<T> where T : class
    {
        protected readonly DbSet<T> _dbSet;
        public Repository(EventsRegistrationDbcontext ctx)
        {
            _dbSet = ctx.Set<T>();
        }

        public async Task AddAsync(T entity, CancellationToken ct = default)
        {
           await _dbSet.AddAsync(entity, ct);
        }

        public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            
           return await  _dbSet.Where(predicate).AsNoTracking<T>().ToListAsync(ct);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking<T>().ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(object Id, CancellationToken ct = default)
        {
           return await _dbSet.FindAsync(Id, ct);
        }

        public void Remove(T entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
        }

        public void Update(T entity, CancellationToken ct = default)
        {
            _dbSet.Update(entity);
        }
    }
}
