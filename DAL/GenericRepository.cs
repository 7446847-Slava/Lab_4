using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TheaterBoxOffice.Core;

namespace TheaterBoxOffice.DAL
{
    public class GenericRepository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public TEntity GetById(int id) => _dbSet.Find(id);
        public IEnumerable<TEntity> GetAll() => _dbSet.ToList();
        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate) => _dbSet.Where(predicate).ToList();
        public void Add(TEntity entity) => _dbSet.Add(entity);
        public void Remove(TEntity entity) => _dbSet.Remove(entity);
    }
}