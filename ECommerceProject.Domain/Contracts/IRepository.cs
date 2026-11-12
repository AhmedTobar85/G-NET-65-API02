using ECommerceProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace ECommerceProject.Domain.Contracts
{
    public interface IRepository<TEntity, TKey> where TEntity:BaseEntity<TKey>
    {
        Task<IReadOnlyList<TEntity?>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(TKey id,CancellationToken ct = default);
        void Add(TEntity entity);
        void Delete(TEntity entity);
        void Update(TEntity entity);
    }
}
