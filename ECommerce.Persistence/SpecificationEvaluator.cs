using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.ProductModule;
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
        // هيكون جواه Method to Create All Query

        public static IQueryable<TEntity> CreateQuery<TEntity , TKey>(IQueryable<TEntity> EntryPoint , ISpecification<TEntity , TKey> specification) where TEntity : BaseEntity<TKey>
        {
            var Query = EntryPoint;
            if (specification is not null)
            {
                // ==> Where
                if (specification.Criteria is not null)
                {
                    Query = Query.Where(specification.Criteria);
                }

                // ==> Includes
                if (specification.IncludeExpression is not null && specification.IncludeExpression.Any())
                {

                    /*
                    ////// Inject For Include 
                    ////foreach (var IncludeExp in specification.IncludeExpression)
                    ////{
                    ////    Query = Query.Include(IncludeExp);
                    ////}
                    ///*/

                    Query = specification.IncludeExpression.Aggregate(Query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));


                }

                // Order By
                if (specification.OrderBy is not null)
                {
                    Query = Query.OrderBy(specification.OrderBy);
                }

                // Order By Descending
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
