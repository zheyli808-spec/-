using System;
using System.Windows;
using Mouse.Bootstrapper;

namespace Mouse.View
{
    /// <summary>
    /// Точка входа WPF-приложения. Создаёт зависимости через Bootstrapper
    /// и открывает главное представление через менеджеры ViewModel и View.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // SQL Server LocalDB ищет прикрепляемый MDF в каталоге приложения.
            AppDomain.CurrentDomain.SetData(
                "DataDirectory",
                AppDomain.CurrentDomain.BaseDirectory);

            try
            {
                var bootstrapper = new ApplicationBootstrapper();
                var viewManager = new ViewManager();
                var viewModelManager = new ViewModelManager(
                    bootstrapper.CreateModel(),
                    viewManager);

                MainWindow = viewModelManager.CreateMainView();
                viewModelManager.ShowMainView();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось запустить приложение.\n\n" + exception.Message,
                    "Ошибка запуска",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(-1);
            }
        }
    }
}
