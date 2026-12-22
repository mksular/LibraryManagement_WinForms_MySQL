using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace LibraryManagement.DAL.Repositories
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        List<T> GetAllIncluding(params Expression<Func<T, object>>[] includes);
        T? GetById(params object[] keyValues);
        List<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        bool DeleteById(params object[] keyValues);
    }
}
