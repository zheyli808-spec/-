using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Mouse.Interfaces;

namespace Mouse.DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T>
        where T : class, IDomainObject
    {
        private readonly DBContext _context;
        private readonly DbSet<T> _dbSet;

        public EntityRepository(DBContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }



        /// <summary>
        /// Добавляет новую запись в базу данных и сохраняет изменения.
        /// </summary>
        /// <param name="entity">Объект, который необходимо добавить в базу данных.</param>
        public void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }


        /// <summary>
        /// Находит и удаляет запись по идентификатору.
        /// Сохраняет изменения в базе данных.
        /// </summary>
        /// <param name="entity">Объект, содержащий идентификатор удаляемой записи.</param>
        public void Delete(T entity)
        {
            T existingEntity = _dbSet.Find(entity.ID);

            if (existingEntity != null)
            {
                _dbSet.Remove(existingEntity);
                _context.SaveChanges();
            }
        }


        /// <summary>
        /// Возвращает список всех записей из таблицы.
        /// </summary>
        /// <returns>Список всех записей указанного типа.</returns>
        public List<T> GetAll()
        {
            return _dbSet.ToList();
        }


        /// <summary>
        /// Находит и возвращает запись по указанному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор записи для поиска.</param>
        /// <returns>Найденная запись или null, если запись отсутствует.</returns>
        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }



        /// <summary>
        /// Обновляет данные существующей записи и сохраняет изменения.
        /// </summary>
        /// <param name="entity">Объект с обновлёнными данными записи.</param>
        public void Update(T entity)
        {
            T existingEntity = _dbSet.Find(entity.ID);

            if (existingEntity != null)
            {
                _context.Entry(existingEntity).CurrentValues
                    .SetValues(entity);

                _context.SaveChanges();
            }
        }
    }
}
