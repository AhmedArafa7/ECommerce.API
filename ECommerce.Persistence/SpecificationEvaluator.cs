using ECommerce.Domin.Contracts;
using ECommerce.Domin.Enities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence
{
    public class SpecificationEvaluator
    {
        // method to createQuery
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> EntryPoit,
            ISpecification<TEntity, Tkey> specification) where TEntity : BaseEntity<Tkey>
        {
            var Query = EntryPoit;

            if (specification != null)
            {
                // where
                if (specification.Criteria != null)
                {
                    Query = Query.Where(specification.Criteria);
                }
                // Includes
                if (specification.IncludeExpression is not null && specification.IncludeExpression.Any())
                {
                    Query = specification.IncludeExpression.Aggregate
                        (Query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));
                }
                // Order by
                if (specification.OrderBy is not null)
                {
                    Query = Query.OrderBy(specification.OrderBy);
                }
                if (specification.OrderByDescending is not null)
                {
                    Query = Query.OrderByDescending(specification.OrderByDescending);
                }
                // Pagination
                if (specification.IsPaginated)
                {
                    Query = Query.Skip(specification.Skip).Take(specification.Take);
                }
            }
            return Query;
        }
    }
}
// _dbContext.Products.Where().Include().OrderBy()