using System;
using System.Collections.Generic;
using LibraryManagement.DAL.Context;

namespace LibraryManagement.DAL.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        LibraryDbContext Context { get; }
        IRepository<T> Repository<T>() where T : class;
        int SaveChanges();
        void DetachAll();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(LibraryDbContext context)
        {
            _context = context;
        }

        public LibraryDbContext Context => _context;

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new Repository<T>(_context);
            }
            return (IRepository<T>)_repositories[type];
        }

        public int SaveChanges() => _context.SaveChanges();

        public void DetachAll() => _context.ChangeTracker.Clear();

        public void Dispose() => _context.Dispose();
    }
}
