using System;
using System.Collections.Generic;
using BaseView = Mouse.View.Views.View;

namespace Mouse.View
{
    /// <summary>
    /// Регистрирует представления и управляет их отображением.
    /// </summary>
    public sealed class ViewManager
    {
        private readonly Dictionary<Type, BaseView> _views =
            new Dictionary<Type, BaseView>();

        public void Register<TViewModel>(BaseView view)
        {
            if (view == null)
                throw new ArgumentNullException(nameof(view));

            _views[typeof(TViewModel)] = view;
        }

        public BaseView Show<TViewModel>(TViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            BaseView view;
            if (!_views.TryGetValue(typeof(TViewModel), out view))
            {
                throw new InvalidOperationException(
                    "Для ViewModel " + typeof(TViewModel).Name + " не зарегистрировано представление.");
            }

            view.DataContext = viewModel;
            view.Show();
            return view;
        }

        public void Close<TViewModel>()
        {
            BaseView view;
            if (_views.TryGetValue(typeof(TViewModel), out view))
            {
                view.Close();
                _views.Remove(typeof(TViewModel));
            }
        }
    }
}
