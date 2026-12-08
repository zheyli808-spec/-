using Ninject.Modules;
using Mouse.Interfaces;
using Mouse.Core;
using Mouse.Core.Interfaces;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.DataAccessLayer
{
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Регистрирует зависимости между интерфейсами и их реализациями в Ninject.
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<MouseModel>>()
                .To<MouseDapperRepository>()
                .InSingletonScope();

            Bind<IMouseService>()
                .To<MouseService>()
                .InSingletonScope();

            Bind<ILogic>()
                .To<Logic>()
                .InSingletonScope();

            Bind<IModel>()
                .To<Logic>()
                .InSingletonScope();
        }
    }
}