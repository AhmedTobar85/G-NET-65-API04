using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Infrastructure.Data.Contexts;
using ECommerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace ECommerce.Infrastructure.Repositories
{
    internal class Repository<TEntity, TKey>(StoreDbContext dbContext) : IRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
           => await dbContext.Set<TEntity>().ToListAsync(ct);
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.ToListAsync();
        }
        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
           => await dbContext.Set<TEntity>().FindAsync(id, ct);
        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
          var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return  await query.FirstOrDefaultAsync();
        }
   
        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);
        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec).CountAsync(ct);
        }
    }
}
