using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities;
using ECommerceProject.Infrastructure.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Infrastructure.Repositories
{
    internal class UnitOfWork(ECommerceDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public IRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName, out object? value))
                return(IRepository<TEntity,TKey>) value;
            else
            {
                var repo = new Repository<TEntity, TKey>(dbContext);
                _repositories[typeName] = repo;
                return repo;
            }
               
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
       => await dbContext.SaveChangesAsync(ct);
    }
}
