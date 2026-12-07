using System;
using System.Collections.Generic;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.Core.Interfaces
{
    public interface IModel
    {
        event EventHandler OperationCompleted;

        /// <summary>
        /// Создаёт новую мышку с указанными данными.
        /// </summary>
        /// <param name="name">Имя мышки.</param>
        /// <param name="color">Цвет мышки.</param>
        /// <param name="age">Возраст мышки.</param>
        /// <param name="weight">Вес мышки в граммах.</param>
        /// <param name="isVaccinated">Признак вакцинации мышки.</param>
        /// <returns>Созданный объект мышки.</returns>
        MouseModel CreateMouse(
            string name,
            string color,
            int age,
            double weight,
            bool isVaccinated);

        /// <summary>
        /// Получает список всех мышек.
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
        /// Изменяет данные мышки с указанным идентификатором.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <param name="name">Новое имя мышки.</param>
        /// <param name="color">Новый цвет мышки.</param>
        /// <param name="age">Новый возраст мышки.</param>
        /// <param name="weight">Новый вес мышки в граммах.</param>
        /// <param name="isVaccinated">Новый признак вакцинации мышки.</param>
        /// <returns>True, если данные мышки успешно обновлены; иначе false.</returns>
        bool UpdateMouse(
            int id,
            string name,
            string color,
            int age,
            double weight,
            bool isVaccinated);

        /// <summary>
        /// Удаляет мышку с указанным идентификатором.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>True, если мышка успешно удалена; иначе false.</returns>
        bool DeleteMouse(int id);

        /// <summary>
        /// Получает список мышек указанного цвета.
        /// </summary>
        /// <param name="color">Цвет мышек для поиска.</param>
        /// <returns>Список мышек указанного цвета.</returns>
        List<MouseModel> GetMiceByColor(string color);

        /// <summary>
        /// Получает список всех привитых мышек.
        /// </summary>
        /// <returns>Список привитых мышек.</returns>
        List<MouseModel> GetVaccinatedMice();

        /// <summary>
        /// Вычисляет средний вес всех мышек.
        /// </summary>
        /// <returns>Средний вес мышек в граммах.</returns>
        double GetAverageWeight();
    }
}