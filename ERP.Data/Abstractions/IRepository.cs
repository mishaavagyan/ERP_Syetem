using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Data.Abstractions
{
    public interface IRepository<T> where T : class
    {
        public  Task<T?> GetAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>>? include = null);
        public void Update(T entity);
        public void Delete(T entity); 
        public Task AddAsync(T entity);
        public IQueryable<T> GetAllAsQueryable();
        
    }       
            
}
