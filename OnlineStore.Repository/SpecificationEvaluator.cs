using Microsoft.EntityFrameworkCore;
using OnlineStore.Core.Entities;
using OnlineStore.Core.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Repository
{
    public static class SpecificationEvaluator<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        public static IQueryable<TEntity> CreateQuery(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> specifications)
        {
            var query = inputQuery;
            if(specifications.Cratria is not null)
            {
                query = query.Where(specifications.Cratria);
            }
            if(specifications.OrderBy is not null)
            {
                query = query.OrderBy(specifications.OrderBy);

            }
            if (specifications.OrderByDescending is not null)
            {
                query = query.OrderByDescending(specifications.OrderByDescending);

            }
            if (specifications.IsPagenationEnabled )
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }
            query = specifications.Includes.Aggregate(query,(currentQuery,includeExpression) => currentQuery.Include(includeExpression));
            return query;
        }
    }
}
