using OnlineStore.Core.Entities;
using OnlineStore.Core.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core
{
    public interface IUnitOfWork
    {
        Task<int> CompleteAsync();
        IBasketRepository Basket { get; set; }
        IGenraticRepository<TEntity,TKey>  Repository<TEntity, TKey>() where TEntity :BaseEntity<TKey>;
    }
}
