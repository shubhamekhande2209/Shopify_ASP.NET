using OnlineStore.Core.Entities;
using OnlineStore.Core.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IRepositories
{
    public interface IGenraticRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications);
        Task<TEntity> GetAsync(ISpecifications<TEntity, TKey> specifications);
        Task AddAsync(TEntity entity);
        Task<int> GetCountAsync(ISpecifications<TEntity,TKey> specifications);
        void Update(TEntity entity);
        void Delete(TEntity entity);


    }
}
