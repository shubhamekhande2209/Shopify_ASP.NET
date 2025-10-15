using OnlineStore.Core;
using OnlineStore.Core.Entities;
using OnlineStore.Core.IRepositories;
using OnlineStore.Repository.Data.Contexts;
using OnlineStore.Repository.Repositories;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _context;
        private Hashtable _repositories;
        public UnitOfWork(StoreDbContext context, IConnectionMultiplexer redix)
        {
            _context= context;
            _repositories= new Hashtable();
            Basket = new BasketRepository(redix);
        }

        public IBasketRepository Basket { get ; set; }

        public async Task<int> CompleteAsync()=> await _context.SaveChangesAsync();

        public IGenraticRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var type = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var Repository = new GenraticRepository<TEntity,TKey>(_context);
                _repositories.Add(type, Repository);
            }
            return _repositories[type] as IGenraticRepository<TEntity, TKey>;
        }
    }
}
