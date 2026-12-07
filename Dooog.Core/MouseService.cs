
using System.Collections.Generic;
using Mouse.Interfaces;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.Core
{
    public class MouseService : IMouseService
    {
        private readonly IRepository<MouseModel> _repository;

        public MouseService(IRepository<MouseModel> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Создаёт новую мышку и добавляет её в базу данных.
        /// </summary>
        /// <param name="name">Имя мышки.</param>
        /// <param name="color">Цвет мышки.</param>
        /// <param name="age">Возраст мышки.</param>
        /// <param name="weight">Вес мышки в граммах.</param>
        /// <param name="isVaccinated">Признак вакцинации мышки.</param>
        /// <returns>Созданный объект мышки.</returns>
        public MouseModel CreateMouse(
            string name,
            string color,
            int age,
            double weight,
            bool isVaccinated)
        {
            MouseModel mouse = new MouseModel(
                0,
                name,
                color,
                age,
                weight,
                isVaccinated);

            _repository.Add(mouse);

            return mouse;
        }

        /// <summary>
        /// Возвращает список всех мышек.
        /// </summary>
        /// <returns>Список всех мышек.</returns>
        public List<MouseModel> GetAllMice()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Находит мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>Найденная мышка или null, если мышка не найдена.</returns>
        public MouseModel GetMouseById(int id)
        {
            return _repository.GetById(id);
        }

        /// <summary>
        /// Обновляет данные существующей мышки.
        /// </summary>
        /// <param name="mouse">Объект мышки с обновлёнными данными.</param>
        /// <returns>True, если мышка успешно обновлена; иначе false.</returns>
        public bool UpdateMouse(MouseModel mouse)
        {
            if (_repository.GetById(mouse.ID) == null)
                return false;

            _repository.Update(mouse);
            return true;
        }

        /// <summary>
        /// Удаляет мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>True, если мышка успешно удалена; иначе false.</returns>
        public bool DeleteMouse(int id)
        {
            MouseModel mouse = _repository.GetById(id);

            if (mouse == null)
                return false;

            _repository.Delete(mouse);
            return true;
        }
    }
}

