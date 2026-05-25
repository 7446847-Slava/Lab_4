using System;
using System.Collections.Generic;
using TheaterBoxOffice.Core;

namespace TheaterBoxOffice.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TheaterContext _context;
        private Dictionary<Type, object> _repositories;

        public UnitOfWork(TheaterContext context)
        {
            _context = context;
            _context.Database.EnsureCreated(); 
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories == null) _repositories = new Dictionary<Type, object>();
            var type = typeof(TEntity);
            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new GenericRepository<TEntity>(_context);
                _repositories.Add(type, repositoryInstance);
            }
            return (IRepository<TEntity>)_repositories[type];
        }

        public void Save() => _context.SaveChanges();
        public void Dispose() => _context.Dispose();
    }
}