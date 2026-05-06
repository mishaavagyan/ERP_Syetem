using ERP.Data.Abstractions;
using ERP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ERP.Data.Implementations
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ErpSystemContext _context;
        private readonly DbSet<T> _dbSet;
        public Repository(ErpSystemContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public IQueryable<T> GetAllAsQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate,Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _dbSet;

            if (include != null)
                query = include(query);

            return await query.FirstOrDefaultAsync(predicate);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }
}
