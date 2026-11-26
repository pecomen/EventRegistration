using System;
using System.Collections.Generic;
using System.Text;
 
namespace Repository
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<T> Repository<T>() where T : class;

        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task BeginTransaction(CancellationToken ct = default);

        Task BeginTransactionCommit(CancellationToken ct = default);

        Task RollbackTransaction(CancellationToken ct = default);
    }
}
