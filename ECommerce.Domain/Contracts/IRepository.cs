using ECommerce.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Contracts
{
    public interface IRepository<TEntity, TKey> where TEntity:BaseEntity<TKey>
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> spec,CancellationToken ct = default);
        Task<TEntity?>GetByIdAsync(TKey id, CancellationToken ct = default);
        Task<TEntity?>GetByIdAsync(ISpecifications<TEntity,TKey> spec, CancellationToken ct = default);
        Task<int>CountAsync(ISpecifications<TEntity,TKey>spec,CancellationToken ct = default);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
