using System.Linq.Expressions;

namespace Repository
{
    public interface IRepository<T> where T: class
    {
        Task<T?> GetByIdAsync(object Id, CancellationToken ct = default);

        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

        Task<IReadOnlyList<T>> FindAsync(Expression<Func<T,bool>> predicate, CancellationToken ct = default);

        Task AddAsync (T entity, CancellationToken ct = default);

        void Update(T entity, CancellationToken ct = default);
        void Remove(T entity, CancellationToken ct = default);
        
    }
}
