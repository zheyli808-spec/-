
using System;
using System.Collections.Generic;
using Mouse.Core.Interfaces;
using Mouse.Shared;
using Mouse.Shared.DTO;
using Mouse.Shared.Events;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.Presenter
{
    public class Presenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        /// <summary>
        /// Хранит локальный список мышек для отображения и обработки операций.
        /// </summary>
        private readonly List<MouseDto> _mice = new List<MouseDto>();

        public Presenter(IView view, IModel model)
        {
            _view = view;
            _model = model;

            _view.CreateMouseRequested += CreateMouse;
            _view.ShowAllMiceRequested += ShowAllMice;
            _view.FindMouseRequested += FindMouse;
            _view.UpdateMouseRequested += UpdateMouse;
            _view.DeleteMouseRequested += DeleteMouse;
            _view.FindByColorRequested += FindByColor;
            _view.ShowVaccinatedMiceRequested += ShowVaccinatedMice;
            _view.ShowAverageWeightRequested += ShowAverageWeight;

        }

        /// <summary>
        /// Загружает мышек из модели и отображает их.
        /// </summary>
        public void Initialize()
        {
            List<MouseModel> mice = _model.GetAllMice();

            _mice.Clear();
            _mice.AddRange(ConvertToDtoList(mice));

            _view.ShowMice(new List<MouseDto>(_mice));
        }

        /// <summary>
        /// Создаёт мышку и добавляет её в локальный список.
        /// </summary>
        private void CreateMouse(object sender, MouseViewEventArgs e)
        {
            try
            {
                MouseModel mouse = _model.CreateMouse(
                    e.Mouse.Name,
                    e.Mouse.Color,
                    e.Mouse.Age,
                    e.Mouse.Weight,
                    e.Mouse.IsVaccinated);

                _mice.Add(ConvertToDto(mouse));

                _view.ShowMice(new List<MouseDto>(_mice));
                _view.ShowMessage("Мышка успешно создана.");
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Отображает все мышки из локального списка.
        /// </summary>
        private void ShowAllMice(object sender, EventArgs e)
        {
            _view.ShowMice(new List<MouseDto>(_mice));
        }

        /// <summary>
        /// Находит мышку в локальном списке по ID.
        /// </summary>
        private void FindMouse(object sender, MouseViewEventArgs e)
        {
            MouseDto mouse = FindMouseInList(e.ID);

            if (mouse == null)
            {
                _view.ShowMessage("Мышка не найдена.");
                return;
            }

            _view.ShowMouse(mouse);
        }

        /// <summary>
        /// Обновляет мышку в модели и локальном списке.
        /// </summary>
        private void UpdateMouse(object sender, MouseViewEventArgs e)
        {
            try
            {
                bool result = _model.UpdateMouse(
                    e.Mouse.ID,
                    e.Mouse.Name,
                    e.Mouse.Color,
                    e.Mouse.Age,
                    e.Mouse.Weight,
                    e.Mouse.IsVaccinated);

                if (!result)
                {
                    _view.ShowMessage("Мышка не найдена.");
                    return;
                }

                int index = FindMouseIndex(e.Mouse.ID);

                if (index >= 0)
                {
                    _mice[index] = new MouseDto
                    {
                        ID = e.Mouse.ID,
                        Name = e.Mouse.Name,
                        Color = e.Mouse.Color,
                        Age = e.Mouse.Age,
                        Weight = e.Mouse.Weight,
                        IsVaccinated = e.Mouse.IsVaccinated
                    };
                }

                _view.ShowMice(new List<MouseDto>(_mice));
                _view.ShowMessage("Данные мышки обновлены.");
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message);
            }
        }

        /// <summary>
        /// Удаляет мышку из модели и локального списка.
        /// </summary>
        private void DeleteMouse(object sender, MouseViewEventArgs e)
        {
            bool result = _model.DeleteMouse(e.ID);

            if (!result)
            {
                _view.ShowMessage("Мышка не найдена.");
                return;
            }

            int index = FindMouseIndex(e.ID);

            if (index >= 0)
            {
                _mice.RemoveAt(index);
            }

            _view.ShowMice(new List<MouseDto>(_mice));
            _view.ShowMessage("Мышка удалена.");
        }

        /// <summary>
        /// Отображает мышек выбранного цвета из локального списка.
        /// </summary>
        private void FindByColor(object sender, MouseViewEventArgs e)
        {
            List<MouseDto> result = new List<MouseDto>();

            foreach (MouseDto mouse in _mice)
            {
                if (mouse.Color == e.Color)
                {
                    result.Add(mouse);
                }
            }

            _view.ShowMice(result);
        }

        /// <summary>
        /// Отображает привитых мышек из локального списка.
        /// </summary>
        private void ShowVaccinatedMice(object sender, EventArgs e)
        {
            List<MouseDto> result = new List<MouseDto>();

            foreach (MouseDto mouse in _mice)
            {
                if (mouse.IsVaccinated)
                {
                    result.Add(mouse);
                }
            }

            _view.ShowMice(result);
        }

        /// <summary>
        /// Вычисляет и отображает средний вес мышек из локального списка.
        /// </summary>
        private void ShowAverageWeight(object sender, EventArgs e)
        {
            double totalWeight = 0;

            foreach (MouseDto mouse in _mice)
            {
                totalWeight += mouse.Weight;
            }

            double averageWeight = 0;

            if (_mice.Count > 0)
            {
                averageWeight = totalWeight / _mice.Count;
            }

            _view.ShowAverageWeight(averageWeight);
        }

        /// <summary>
        /// Находит мышку в локальном списке по идентификатору.
        /// </summary>
        private MouseDto FindMouseInList(int id)
        {
            int index = FindMouseIndex(id);

            if (index >= 0)
            {
                return _mice[index];
            }

            return null;
        }

        /// <summary>
        /// Возвращает индекс мышки в локальном списке по идентификатору.
        /// </summary>
        private int FindMouseIndex(int id)
        {
            for (int i = 0; i < _mice.Count; i++)
            {
                if (_mice[i].ID == id)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Преобразует объект мышки модели в объект передачи данных.
        /// </summary>
        private MouseDto ConvertToDto(MouseModel mouse)
        {
            if (mouse == null)
                return null;

            return new MouseDto
            {
                ID = mouse.ID,
                Name = mouse.Name,
                Color = mouse.Color,
                Age = mouse.Age,
                Weight = mouse.Weight,
                IsVaccinated = mouse.IsVaccinated
            };
        }

        /// <summary>
        /// Преобразует список мышек модели в список объектов передачи данных.
        /// </summary>
        private List<MouseDto> ConvertToDtoList(List<MouseModel> mice)
        {
            List<MouseDto> result = new List<MouseDto>();

            foreach (MouseModel mouse in mice)
            {
                result.Add(ConvertToDto(mouse));
            }

            return result;
        }
    }
}
