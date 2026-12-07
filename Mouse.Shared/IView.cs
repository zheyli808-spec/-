using System;
using System.Collections.Generic;
using Mouse.Shared.DTO;
using Mouse.Shared.Events;

namespace Mouse.Shared
{
    public interface IView
    {
        /// <summary>
        /// Возникает при запросе на создание мышки.
        /// </summary>
        event EventHandler<MouseViewEventArgs> CreateMouseRequested;

        /// <summary>
        /// Возникает при запросе на отображение всех мышек.
        /// </summary>
        event EventHandler ShowAllMiceRequested;

        /// <summary>
        /// Возникает при запросе на поиск мышки по ID.
        /// </summary>
        event EventHandler<MouseViewEventArgs> FindMouseRequested;

        /// <summary>
        /// Возникает при запросе на изменение данных мышки.
        /// </summary>
        event EventHandler<MouseViewEventArgs> UpdateMouseRequested;

        /// <summary>
        /// Возникает при запросе на удаление мышки.
        /// </summary>
        event EventHandler<MouseViewEventArgs> DeleteMouseRequested;

        /// <summary>
        /// Возникает при запросе на поиск мышек по цвету.
        /// </summary>
        event EventHandler<MouseViewEventArgs> FindByColorRequested;

        /// <summary>
        /// Возникает при запросе на отображение привитых мышек.
        /// </summary>
        event EventHandler ShowVaccinatedMiceRequested;

        /// <summary>
        /// Возникает при запросе на отображение среднего веса мышек.
        /// </summary>
        event EventHandler ShowAverageWeightRequested;



        /// <summary>
        /// Отображает список мышек.
        /// </summary>
        /// <param name="mice">Список мышек для отображения.</param>
        void ShowMice(List<MouseDto> mice);

        /// <summary>
        /// Отображает данные одной мышки.
        /// </summary>
        /// <param name="mouse">Мышка, данные которой необходимо отобразить.</param>
        void ShowMouse(MouseDto mouse);

        /// <summary>
        /// Отображает сообщение пользователю.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);

        /// <summary>
        /// Отображает средний вес мышек.
        /// </summary>
        /// <param name="weight">Средний вес мышек.</param>
        void ShowAverageWeight(double weight);
    }
}