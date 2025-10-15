using Microsoft.EntityFrameworkCore;
using OnlineStore.Core.Entities;
using OnlineStore.Core.IRepositories;
using OnlineStore.Core.Specifications;
using OnlineStore.Repository.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Repository.Repositories
{
    public class GenraticRepository<TEntity, TKey> : IGenraticRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _Context;
        public GenraticRepository(StoreDbContext context)
        {
            _Context = context;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator<TEntity, TKey>.CreateQuery(_Context.Set<TEntity>(),specifications).ToListAsync();
        }

        public async Task<TEntity> GetAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator<TEntity, TKey>.CreateQuery(_Context.Set<TEntity>(),specifications).FirstOrDefaultAsync();


        }

        public async Task AddAsync(TEntity entity)
        {
          await _Context.AddAsync(entity);
        }

        public void Update(TEntity entity)
        {
             _Context.Update(entity);

        }

        public void Delete(TEntity entity)
        {

            _Context.Remove(entity);

        }

        public async Task<int> GetCountAsync(ISpecifications<TEntity, TKey> specifications)
        {
            return await SpecificationEvaluator<TEntity, TKey>.CreateQuery(_Context.Set<TEntity>(), specifications).CountAsync();

        }
    }
}
