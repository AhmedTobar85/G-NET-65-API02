using ECommerceProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Domain.Contracts
{
    public  interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        IRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    }
}
