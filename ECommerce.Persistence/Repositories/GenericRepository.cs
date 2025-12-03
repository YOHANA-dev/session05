using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.ProductModule;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(TEntity entity)
         => await _dbContext.Set<TEntity>().AddAsync(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync()
          => await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(int id)
         => await _dbContext.Set<TEntity>().FindAsync(id);

        public void Remove(TEntity entity)
           => _dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
          => _dbContext.Set<TEntity>().Update(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        {
            //// EntryPoint = _dbContext.Products
            //IQueryable<TEntity> Query = _dbContext.Set<TEntity>();

            //  if (specification is not null)
            //  {
            //      if(specification.IncludeExpression is not null && specification.IncludeExpression.Any())
            //      {



            //      }

            var Query = SpecificationEvaluator.CreateQuery(_dbContext.Set<TEntity>(), specification);

            return await Query.ToListAsync();

        }

        public Task<TEntity?> GetByIdAsync(TKey id)
        {
            throw new NotImplementedException();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluator
                .CreateQuery(_dbContext.Set<TEntity>(), specification)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluator
                .CreateQuery(_dbContext.Set<TEntity>(), specification)
                .CountAsync();
        }
        //  return await Query.ToListAsync();
    }
}
