using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specification
{
    public class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {

        #region Includes
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpression { get; } = [];




        // Method to Add Includes to Property
        protected void AddInclude(Expression<Func<TEntity, object>> includeExp)
        {
            IncludeExpression.Add(includeExp);
        }


        #endregion

        #region Where
        public Expression<Func<TEntity, bool>> Criteria { get; }


        public BaseSpecification(Expression<Func<TEntity, bool>> CriteriaExp)
        {
            Criteria = CriteriaExp;
        }
        #endregion

        #region Sotrting

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }


        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExpression)
        {
            OrderBy = OrderByExpression;

        }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> OrderByDescendingExpression)
        {
            OrderByDescending = OrderByDescendingExpression;

        }

        #endregion

        #region Pagination

        public int Skip { get; private set; }

        public int Take { get; private set; }

        public bool IsPaginated { get; set; }

        protected void ApplyPagination(int pageSize, int pageIndex)
        {


            IsPaginated = true;
            Skip = (pageIndex - 1) * pageSize; 
            Take = pageSize;                   

            //Skip = pageSize;
            //Take = (pageIndex - 1) * pageSize;            /// غلط و ركز اكتر من كده 





        }
        #endregion

    }
}
