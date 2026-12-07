using System;
using System.Collections.Generic;
using Mouse.Shared;
using Mouse.Shared.DTO;
using Mouse.Shared.Events;

namespace Mouse.ConsoleApp
{
    public class ConsoleView : IView
    {
        public event EventHandler<MouseViewEventArgs> CreateMouseRequested;
        public event EventHandler ShowAllMiceRequested;
        public event EventHandler<MouseViewEventArgs> FindMouseRequested;
        public event EventHandler<MouseViewEventArgs> UpdateMouseRequested;
        public event EventHandler<MouseViewEventArgs> DeleteMouseRequested;
        public event EventHandler<MouseViewEventArgs> FindByColorRequested;
        public event EventHandler ShowVaccinatedMiceRequested;
        public event EventHandler ShowAverageWeightRequested;

        private bool _isRunning = false;

        /// <summary>
        /// Отображает список мышек в консоли.
        /// Если список пуст, выводит соответствующее сообщение.
        /// </summary>
        /// <param name="mice">Список мышек для отображения.</param>
        public void ShowMice(List<MouseDto> mice)
        {
            if (!_isRunning)
            {
                return;
            }

            Console.WriteLine("\n--- СПИСОК МЫШЕК ---");

            if (mice.Count == 0)
            {
                Console.WriteLine("Список мышек пуст.");
                return;
            }

            foreach (MouseDto mouse in mice)
            {
                Console.WriteLine(
                    $"ID: {mouse.ID}, Имя: {mouse.Name}, " +
                    $"Цвет: {mouse.Color}, Возраст: {mouse.Age}, " +
                    $"Вес: {mouse.Weight} гр, " +
                    $"Привита: {(mouse.IsVaccinated ? "Да" : "Нет")}");
            }
        }

        /// <summary>
        /// Отображает информацию о мышке.
        /// Если мышка не найдена, выводит соответствующее сообщение.
        /// </summary>
        /// <param name="mouse">Мышка для отображения.</param>
        public void ShowMouse(MouseDto mouse)
        {
            if (mouse == null)
            {
                Console.WriteLine("Мышка не найдена.");
                return;
            }

            Console.WriteLine(
                $"ID: {mouse.ID}, Имя: {mouse.Name}, " +
                $"Цвет: {mouse.Color}, Возраст: {mouse.Age}, " +
                $"Вес: {mouse.Weight} гр, " +
                $"Привита: {(mouse.IsVaccinated ? "Да" : "Нет")}");
        }

        /// <summary>
        /// Выводит сообщение в консоль.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// Отображает средний вес мышек в консоли.
        /// </summary>
        /// <param name="weight">Средний вес мышек в граммах.</param>
        public void ShowAverageWeight(double weight)
        {
            Console.WriteLine($"Средний вес мышек: {weight:F3} гр");
        }

        /// <summary>
        /// Запускает главное меню консольного приложения и обрабатывает выбор пользователя.
        /// </summary>
        public void Run()
        {
            _isRunning = true;
            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("       УПРАВЛЕНИЕ МЫШКАМИ");
                Console.WriteLine("================================");
                Console.WriteLine("1. Создать мышку");
                Console.WriteLine("2. Показать всех мышек");
                Console.WriteLine("3. Найти мышку по ID");
                Console.WriteLine("4. Изменить мышку");
                Console.WriteLine("5. Удалить мышку");
                Console.WriteLine("6. Найти мышек по цвету");
                Console.WriteLine("7. Показать привитых мышек");
                Console.WriteLine("8. Показать средний вес мышек");
                Console.WriteLine("0. Выход");
                Console.WriteLine("================================");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateMouse();
                        break;

                    case "2":
                        ShowAllMiceRequested?.Invoke(this, EventArgs.Empty);
                        break;

                    case "3":
                        FindMouse();
                        break;

                    case "4":
                        UpdateMouse();
                        break;

                    case "5":
                        DeleteMouse();
                        break;

                    case "6":
                        FindByColor();
                        break;

                    case "7":
                        ShowVaccinatedMiceRequested?.Invoke(this, EventArgs.Empty);
                        break;

                    case "8":
                        ShowAverageWeightRequested?.Invoke(this, EventArgs.Empty);
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Программа завершена.");
                        break;

                    default:
                        Console.WriteLine("Такого пункта нет.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Нажмите Enter, чтобы вернуться в меню.");
                    Console.ReadLine();
                }
            }
        }

        /// <summary>
        /// Считывает данные новой мышки и отправляет событие её создания.
        /// </summary>
        private void CreateMouse()
        {
            Console.WriteLine("\n--- СОЗДАНИЕ МЫШКИ ---");

            MouseDto mouse = ReadMouseData();

            CreateMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs { Mouse = mouse });
        }

        /// <summary>
        /// Считывает ID мышки и отправляет событие её поиска.
        /// </summary>
        private void FindMouse()
        {
            Console.Write("Введите ID мышки: ");
            int id = ReadInt();

            FindMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs { ID = id });
        }

        /// <summary>
        /// Считывает ID мышки и новые данные, затем отправляет событие её изменения.
        /// </summary>
        private void UpdateMouse()
        {
            Console.WriteLine("\n--- ИЗМЕНЕНИЕ МЫШКИ ---");

            Console.Write("Введите ID мышки: ");
            int id = ReadInt();

            MouseDto mouse = ReadMouseData();
            mouse.ID = id;

            UpdateMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs { Mouse = mouse });
        }

        /// <summary>
        /// Считывает ID мышки и отправляет событие её удаления.
        /// </summary>
        private void DeleteMouse()
        {
            Console.Write("Введите ID мышки для удаления: ");
            int id = ReadInt();

            DeleteMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs { ID = id });
        }

        /// <summary>
        /// Считывает цвет мышки и отправляет событие поиска мышек по цвету.
        /// </summary>
        private void FindByColor()
        {
            string color = ReadColor();

            FindByColorRequested?.Invoke(
                this,
                new MouseViewEventArgs { Color = color });
        }

        /// <summary>
        /// Считывает данные мышки из консоли и возвращает заполненный объект MouseDto.
        /// </summary>
        /// <returns>Объект MouseDto с введёнными данными мышки.</returns>
        private MouseDto ReadMouseData()
        {
            MouseDto mouse = new MouseDto();

            Console.Write("Имя: ");
            mouse.Name = Console.ReadLine();

            mouse.Color = ReadColor();

            Console.Write("Возраст: ");
            mouse.Age = ReadInt();

            Console.Write("Вес в гр: ");
            mouse.Weight = ReadDouble();

            Console.Write("Привита? (да/нет): ");
            mouse.IsVaccinated = ReadBool();

            return mouse;
        }

        /// <summary>
        /// Предлагает пользователю выбрать цвет мышки из списка.
        /// Повторяет ввод, пока не будет выбран допустимый номер.
        /// </summary>
        /// <returns>Название выбранного цвета.</returns>
        private string ReadColor()
        {
            string[] colors =
            {
        "Белый", "Серый", "Чёрный", "Коричневый",
        "Рыжый", "Красный", "Желтый"
        };

            Console.WriteLine("Выберите цвет мышки:");

            for (int i = 0; i < colors.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {colors[i]}");
            }

            while (true)
            {
                Console.Write("Ваш выбор: ");

                if (int.TryParse(Console.ReadLine(), out int number) &&
                    number >= 1 && number <= colors.Length)
                {
                    return colors[number - 1];
                }

                Console.WriteLine("Нет такого номера. Попробуйте ещё раз.");
            }
        }

        /// <summary>
        /// Считывает целое число из консоли.
        /// Повторяет ввод, пока пользователь не введёт корректное целое число.
        /// </summary>
        /// <returns>Введённое целое число.</returns>
        private int ReadInt()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }

                Console.Write("Введите целое число: ");
            }
        }

        /// <summary>
        /// Считывает вещественное число из консоли.
        /// Поддерживает ввод с точкой или запятой и повторяет ввод при ошибке.
        /// </summary>
        /// <returns>Введённое вещественное число.</returns>
        private double ReadDouble()
        {
            while (true)
            {
                string input = Console.ReadLine();
                input = input.Replace('.', ',');

                if (double.TryParse(input, out double value) &&
                    !double.IsNaN(value) &&
                    !double.IsInfinity(value))
                {
                    return value;
                }

                Console.Write("Введите число, например 0,03: ");
            }
        }

        /// <summary>
        /// Считывает ответ пользователя о вакцинации мышки.
        /// Принимает значения «да» или «нет» без учёта регистра.
        /// </summary>
        /// <returns>True, если мышка привита; иначе false.</returns>
        private bool ReadBool()
        {
            while (true)
            {
                string value = Console.ReadLine();

                if (string.Equals(value, "да",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (string.Equals(value, "нет",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                Console.Write("Введите «да» или «нет»: ");
            }
        }

    }
}
