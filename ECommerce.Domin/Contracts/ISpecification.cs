using ECommerce.Domin.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        // include
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpression { get; }
        // where
        public Expression<Func<TEntity,bool>> Criteria { get; }
        // sort
        public Expression<Func<TEntity, object>> OrderBy { get; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; }
        // pagination
        public int Skip {  get; }
        public int Take { get; }
        public bool IsPaginated { get; }

    }
}
