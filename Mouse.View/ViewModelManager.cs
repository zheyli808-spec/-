using System;
using Mouse.Core.Interfaces;
using Mouse.View.ViewModels;
using Mouse.View.Views;

namespace Mouse.View
{
    /// <summary>
    /// Создаёт ViewModel и связывает её с соответствующим представлением.
    /// </summary>
    public sealed class ViewModelManager
    {
        private readonly IModel _model;
        private readonly ViewManager _viewManager;

        public ViewModelManager(IModel model, ViewManager viewManager)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _viewManager = viewManager ?? throw new ArgumentNullException(nameof(viewManager));
        }

        public MainViewModel MainViewModel { get; private set; }

        public View CreateMainView()
        {
            MainViewModel = new MainViewModel(_model);
            var mainWindow = new MainWindow();

            _viewManager.Register<MainViewModel>(mainWindow);
            return mainWindow;
        }

        public void ShowMainView()
        {
            if (MainViewModel == null)
            {
                throw new InvalidOperationException(
                    "Сначала необходимо создать главное представление.");
            }

            _viewManager.Show(MainViewModel);
        }

        public void CloseMainView()
        {
            _viewManager.Close<MainViewModel>();
        }
    }
}
