using Mouse.Core;
using Mouse.Core.Interfaces;
using Mouse.DataAccessLayer;
using Mouse.Shared;
using Ninject;

namespace Mouse.Bootstrapper
{
    public class ApplicationBootstrapper
    {
        private readonly IKernel _kernel;

        public ApplicationBootstrapper()
        {
            _kernel = new StandardKernel(new SimpleConfigModule());
        }

        /// <summary>
        /// Создаёт модель приложения с помощью контейнера зависимостей Ninject.
        /// </summary>
        /// <returns>Модель приложения, реализующую интерфейс IModel.</returns>
        public IModel CreateModel()
        {
            return _kernel.Get<IModel>();
        }
    }
}