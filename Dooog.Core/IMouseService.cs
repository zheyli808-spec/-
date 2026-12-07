using System.Collections.Generic;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.Core
{
    public interface IMouseService
    {
        /// <summary>
        /// Создаёт новую мышку.
        /// </summary>
        /// <param name="name">Имя мышки.</param>
        /// <param name="color">Цвет мышки.</param>
        /// <param name="age">Возраст мышки.</param>
        /// <param name="weight">Вес мышки в граммах.</param>
        /// <param name="isVaccinated">Признак вакцинации мышки.</param>
        /// <returns>Созданный объект мышки.</returns>
        MouseModel CreateMouse(string name, string color, int age, double weight, bool isVaccinated);

        /// <summary>
        /// Возвращает список всех мышек.
        /// </summary>
        /// <returns>Список всех мышек.</returns>
        List<MouseModel> GetAllMice();

        /// <summary>
        /// Находит мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>Найденная мышка или null, если мышка не найдена.</returns>
        MouseModel GetMouseById(int id);

        /// <summary>
        /// Обновляет данные указанной мышки.
        /// </summary>
        /// <param name="mouse">Объект мышки с обновлёнными данными.</param>
        /// <returns>True, если данные мышки успешно обновлены; иначе false.</returns>
        bool UpdateMouse(MouseModel mouse);

        /// <summary>
        /// Удаляет мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>True, если мышка успешно удалена; иначе false.</returns>
        bool DeleteMouse(int id);
    }
}