using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EventsRegistrationDbcontext _ctx;

        private readonly ConcurrentDictionary<Type, object> _dictRepos;

        private IDbContextTransaction _currentTransaction;

        public UnitOfWork(EventsRegistrationDbcontext ctx, ConcurrentDictionary<Type, object> dictRepos, IDbContextTransaction currentTransaction) {
            _ctx = ctx;
            _dictRepos = dictRepos;
            _currentTransaction = currentTransaction;
        }
        public async Task BeginTransaction(CancellationToken ct = default)
        {
            _currentTransaction ??= await _ctx.Database.BeginTransactionAsync(ct);

        }

        public async Task BeginTransactionCommit(CancellationToken ct = default)
        {
            if (_currentTransaction == null)
            {
                throw new InvalidOperationException("no transaction to commit");
            }
            try
            {
                await _ctx.SaveChangesAsync(ct);

                await _currentTransaction.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                await RollbackTransaction(ct);
                throw;
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async void Dispose()
        {
            await DisposeTransactionAsync();

            await _ctx.DisposeAsync();
        }

        public IRepository<T> Repository<T>() where T : class
        {
            IRepository<T> repository = new Repository<T>(_ctx);
            return (IRepository <T>) _dictRepos.GetOrAdd(typeof(T), repository);
        }

        public async Task RollbackTransaction(CancellationToken ct = default)
        {
            if(_currentTransaction == null)
            {
                throw new InvalidOperationException("no transaction to roll back");
            }
            try
            {
                await _currentTransaction.RollbackAsync(ct);
            }

            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _ctx.SaveChangesAsync(ct);

        }

        private async Task DisposeTransactionAsync()
        {
            if( _currentTransaction != null)
            {
                await _currentTransaction.DisposeAsync();               
              
            }              
            
        }
            
    }
}
