using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using LibraryManagement.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly LibraryDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(LibraryDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual List<T> GetAll() => _dbSet.AsNoTracking().ToList();

        public virtual List<T> GetAllIncluding(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();
        }

        public virtual T? GetById(params object[] keyValues) => _dbSet.Find(keyValues);

        public virtual List<T> Find(Expression<Func<T, bool>> predicate) =>
            _dbSet.AsNoTracking().Where(predicate).ToList();

        public virtual void Add(T entity) => _dbSet.Add(entity);

        public virtual void Update(T entity)
        {
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                // Ensure no stale local tracked entity with same key causes conflict
                var entityType = _context.Model.FindEntityType(typeof(T));
                var keyProps = entityType?.FindPrimaryKey()?.Properties;
                if (keyProps != null)
                {
                    foreach (var local in _dbSet.Local.ToList())
                    {
                        var sameKey = keyProps.All(kp =>
                        {
                            var pi = kp.PropertyInfo;
                            return pi != null && Equals(pi.GetValue(local), pi.GetValue(entity));
                        });
                        if (sameKey && !ReferenceEquals(local, entity))
                        {
                            _context.Entry(local).State = EntityState.Detached;
                        }
                    }
                }
                _dbSet.Attach(entity);
            }
            entry.State = EntityState.Modified;
        }

        public virtual void Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

        public virtual bool DeleteById(params object[] keyValues)
        {
            var entity = _dbSet.Find(keyValues);
            if (entity == null) return false;
            Delete(entity);
            return true;
        }
    }
}
