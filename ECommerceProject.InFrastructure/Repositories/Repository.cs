using ECommerceProject.Domain.Contracts;
using ECommerceProject.Domain.Entities;
using ECommerceProject.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Infrastructure.Repositories
{
    internal class Repository<TEntity, TKey>(ECommerceDbContext dbContext) : IRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IReadOnlyList<TEntity?>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
         => await dbContext.Set<TEntity>().FindAsync(id,ct);

        public void Add(TEntity entity)
            => dbContext.Set<TEntity>().Add(entity);

        public void Delete(TEntity entity)
        => dbContext.Set<TEntity>().Remove(entity);


        public void Update(TEntity entity)
         => dbContext.Set<TEntity>().Update(entity);
    }
}
