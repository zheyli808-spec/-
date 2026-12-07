using Mouse.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.Core
{
    public class Logic : ILogic, IModel
    {
        private readonly IMouseService _mouseService;
        public event EventHandler OperationCompleted;

        public static readonly List<string> MouseColors = new List<string>
        {
            "Белый",
            "Серый",
            "Чёрный",
            "Коричневый",
            "Рыжый",
            "Красный",
            "Желтый"
        };

        public Logic(IMouseService mouseService)
        {
            _mouseService = mouseService;
        }

        /// <summary>
        /// Создаёт новую мышку после проверки введённых данных.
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
            ValidateMouse(name, color, age, weight);

            MouseModel mouse = _mouseService.CreateMouse(
                name,
                color,
                age,
                weight,
                isVaccinated);

            OperationCompleted?.Invoke(this, EventArgs.Empty);

            return mouse;
        }

        /// <summary>
        /// Возвращает список всех мышек.
        /// </summary>
        /// <returns>Список всех мышек.</returns>
        public List<MouseModel> GetAllMice()
        {
            return _mouseService.GetAllMice();
        }

        /// <summary>
        /// Находит мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>Найденная мышка или null, если мышка не найдена.</returns>
        public MouseModel GetMouseById(int id)
        {
            return _mouseService.GetMouseById(id);
        }

        /// <summary>
        /// Изменяет данные мышки после проверки введённых значений.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <param name="name">Новое имя мышки.</param>
        /// <param name="color">Новый цвет мышки.</param>
        /// <param name="age">Новый возраст мышки.</param>
        /// <param name="weight">Новый вес мышки в граммах.</param>
        /// <param name="isVaccinated">Новый признак вакцинации мышки.</param>
        /// <returns>True, если данные мышки успешно обновлены; иначе false.</returns>
        public bool UpdateMouse(
            int id,
            string name,
            string color,
            int age,
            double weight,
            bool isVaccinated)
        {
            MouseModel mouse = _mouseService.GetMouseById(id);

            if (mouse == null)
                return false;

            ValidateMouse(name, color, age, weight);

            mouse.Name = name;
            mouse.Color = color;
            mouse.Age = age;
            mouse.Weight = weight;
            mouse.IsVaccinated = isVaccinated;

            bool result = _mouseService.UpdateMouse(mouse);

            if (result)
                OperationCompleted?.Invoke(this, EventArgs.Empty);

            return result;
        }

        /// <summary>
        /// Удаляет мышку по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мышки.</param>
        /// <returns>True, если мышка успешно удалена; иначе false.</returns>
        public bool DeleteMouse(int id)
        {
            bool result = _mouseService.DeleteMouse(id);

            if (result)
                OperationCompleted?.Invoke(this, EventArgs.Empty);

            return result;
        }

        /// <summary>
        /// Находит мышек по заданному цвету.
        /// </summary>
        /// <param name="color">Цвет мышек для поиска.</param>
        /// <returns>Список мышек указанного цвета.</returns>
        public List<MouseModel> GetMiceByColor(string color)
        {
            return _mouseService.GetAllMice()
                .Where(mouse => string.Equals(
                    mouse.Color,
                    color,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Возвращает список привитых мышек.
        /// </summary>
        /// <returns>Список привитых мышек.</returns>
        public List<MouseModel> GetVaccinatedMice()
        {
            return _mouseService.GetAllMice()
                .Where(mouse => mouse.IsVaccinated)
                .ToList();
        }

        /// <summary>
        /// Рассчитывает средний вес всех мышек.
        /// Если список пуст, возвращает 0.
        /// </summary>
        /// <returns>Средний вес мышек в граммах или 0, если список пуст.</returns>
        public double GetAverageWeight()
        {
            List<MouseModel> mice = _mouseService.GetAllMice();

            if (mice.Count == 0)
                return 0;

            return mice.Average(mouse => mouse.Weight);
        }

        /// <summary>
        /// Проверяет корректность данных мышки.
        /// </summary>
        /// <param name="name">Имя мышки для проверки.</param>
        /// <param name="color">Цвет мышки для проверки.</param>
        /// <param name="age">Возраст мышки для проверки.</param>
        /// <param name="weight">Вес мышки в граммах для проверки.</param>
        private void ValidateMouse(
            string name,
            string color,
            int age,
            double weight)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");

            if (!MouseColors.Contains(color))
                throw new ArgumentException("Выберите цвет из списка.");

            if (age < 0)
                throw new ArgumentException("Возраст не может быть отрицательным.");

            if (weight <= 0 || double.IsNaN(weight) ||
                double.IsInfinity(weight))
                throw new ArgumentException("Вес должен быть положительным числом.");
        }
    }
}

