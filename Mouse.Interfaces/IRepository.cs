
using System.Collections.Generic;

namespace Mouse.Interfaces
{
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет объект в хранилище.
        /// </summary>
        /// <param name="entity">Объект, который необходимо добавить.</param>
        void Add(T entity);

        /// <summary>
        /// Удаляет объект из хранилища.
        /// </summary>
        /// <param name="entity">Объект, который необходимо удалить.</param>
        void Delete(T entity);

        /// <summary>
        /// Возвращает список всех объектов.
        /// </summary>
        /// <returns>Список всех объектов типа T.</returns>
        List<T> GetAll();

        /// <summary>
        /// Находит объект по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <returns>Объект с указанным идентификатором.</returns>
        T GetById(int id);

        /// <summary>
        /// Обновляет данные объекта в хранилище.
        /// </summary>
        /// <param name="entity">Объект с обновлёнными данными.</param>
        void Update(T entity);
    }
}

