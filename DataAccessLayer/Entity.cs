using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Core;
using Shared;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly JerboaContext _context;

        public EntityRepository()
        {
            _context = new JerboaContext();
        }


        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        public bool Delete(int id)
        {
            var entity = _context.Set<T>().Find(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public IEnumerable<T> ReadAll()
        {
            if (typeof(T) == typeof(Jerboa))
            {
                return _context.Set<Jerboa>()
                    .Include(j => j.Color)
                    .ToList() as IEnumerable<T>;
            }

            return _context.Set<T>().ToList();
        }

        public T ReadById(int id)
        {
            if (typeof(T) == typeof(Jerboa))
            {
                return _context.Set<Jerboa>()
                    .Include(j => j.Color)
                    .FirstOrDefault(j => j.Id == id) as T;
            }

            return _context.Set<T>().Find(id);
        }

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
