using ECommerce.Domin.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface ISpecification<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        // Include Expressions
        public ICollection<Expression<Func<TEntity , object>>> IncludeExpression{ get; }

        // Where Expressions

        public Expression<Func<TEntity, bool>> Criteria { get; }

        // Sorting 
        public Expression<Func<TEntity, Object>> OrderBy { get; }
        public Expression<Func<TEntity , Object>> OrderByDescending { get; }

        // Pagination (Optional)
        public int Skip { get; }
        public int Take { get; }
        public bool IsPaginated { get; }

    }
}
