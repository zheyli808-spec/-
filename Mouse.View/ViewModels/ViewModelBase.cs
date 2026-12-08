using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mouse.View.ViewModels
{
    /// <summary>
    /// Базовый класс ViewModel с поддержкой уведомлений WPF об изменении свойств.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
