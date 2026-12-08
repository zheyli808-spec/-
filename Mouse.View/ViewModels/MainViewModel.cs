using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mouse.Core;
using Mouse.Core.Interfaces;
using Mouse.Shared.DTO;

namespace Mouse.View.ViewModels
{
    /// <summary>
    /// ViewModel главного окна. Получает и сохраняет данные через существующую модель приложения.
    /// </summary>
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;
        private readonly RelayCommand _deleteCommand;
        private MouseDto _selectedMouse;
        private string _statusMessage;

        public MainViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            Mouses = new ObservableCollection<MouseDto>();

            AddCommand = new RelayCommand(_ => AddMouse());
            _deleteCommand = new RelayCommand(
                _ => DeleteSelectedMouse(),
                _ => SelectedMouse != null);
            DeleteCommand = _deleteCommand;
            SaveCommand = new RelayCommand(_ => SaveMice());

            LoadMice();
        }

        public ObservableCollection<MouseDto> Mouses { get; }

        public MouseDto SelectedMouse
        {
            get { return _selectedMouse; }
            set
            {
                if (!ReferenceEquals(_selectedMouse, value))
                {
                    _selectedMouse = value;
                    OnPropertyChanged();
                    _deleteCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            private set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }

        private void LoadMice()
        {
            try
            {
                Mouses.Clear();

                foreach (var mouse in _model.GetAllMice())
                {
                    Mouses.Add(new MouseDto
                    {
                        ID = mouse.ID,
                        Name = mouse.Name,
                        Color = mouse.Color,
                        Age = mouse.Age,
                        Weight = mouse.Weight,
                        IsVaccinated = mouse.IsVaccinated
                    });
                }

                StatusMessage = "Загружено записей: " + Mouses.Count + ".";
            }
            catch (Exception exception)
            {
                StatusMessage = "Не удалось загрузить данные из базы: " + exception.Message;
            }
        }

        private void AddMouse()
        {
            var mouse = new MouseDto
            {
                // Новая запись пока имеет ID = 0 и попадёт в базу после нажатия «Сохранить».
                Name = "Новая мышка",
                Color = Logic.MouseColors.Count > 1 ? Logic.MouseColors[1] : Logic.MouseColors[0],
                Age = 0,
                Weight = 1.0,
                IsVaccinated = false
            };

            Mouses.Add(mouse);
            SelectedMouse = mouse;
            StatusMessage = "Добавлена новая строка. Отредактируйте её и нажмите «Сохранить».";
        }

        private void DeleteSelectedMouse()
        {
            if (SelectedMouse == null)
                return;

            MouseDto mouse = SelectedMouse;

            try
            {
                // ID = 0 означает, что запись ещё не сохранена в базе.
                if (mouse.ID > 0 && !_model.DeleteMouse(mouse.ID))
                {
                    StatusMessage = "Не удалось удалить запись: мышка не найдена в базе.";
                    return;
                }

                Mouses.Remove(mouse);
                SelectedMouse = null;
                StatusMessage = mouse.ID > 0
                    ? "Запись удалена из базы данных."
                    : "Новая запись удалена.";
            }
            catch (Exception exception)
            {
                StatusMessage = "Ошибка удаления: " + exception.Message;
            }
        }

        private void SaveMice()
        {
            int createdCount = 0;
            int updatedCount = 0;

            try
            {
                foreach (MouseDto mouse in Mouses)
                {
                    if (mouse.ID <= 0)
                    {
                        var createdMouse = _model.CreateMouse(
                            mouse.Name,
                            mouse.Color,
                            mouse.Age,
                            mouse.Weight,
                            mouse.IsVaccinated);

                        mouse.ID = createdMouse.ID;
                        createdCount++;
                    }
                    else
                    {
                        bool updated = _model.UpdateMouse(
                            mouse.ID,
                            mouse.Name,
                            mouse.Color,
                            mouse.Age,
                            mouse.Weight,
                            mouse.IsVaccinated);

                        if (!updated)
                        {
                            throw new InvalidOperationException(
                                "Запись с ID " + mouse.ID + " не найдена в базе данных.");
                        }

                        updatedCount++;
                    }
                }

                StatusMessage = string.Format(
                    "Сохранение завершено. Добавлено: {0}; обновлено: {1}.",
                    createdCount,
                    updatedCount);
            }
            catch (Exception exception)
            {
                // Уже успешно сохранённые строки остаются с присвоенными ID,
                // поэтому повторное нажатие не создаст их дубликаты.
                StatusMessage = "Ошибка сохранения: " + exception.Message;
            }
        }
    }
}
