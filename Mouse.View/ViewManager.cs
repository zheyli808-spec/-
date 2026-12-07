
using System;
using System.Collections.Generic;
using BaseView = Mouse.View.Views.View;

namespace Mouse.View
{
    public class ViewManager
    {
        private readonly Dictionary<Type, BaseView> _views =
            new Dictionary<Type, BaseView>();

        public void Register<TViewModel>(BaseView view)
        {
            _views[typeof(TViewModel)] = view;
        }

        public void Show<TViewModel>(TViewModel viewModel)
        {
            if (_views.TryGetValue(typeof(TViewModel), out BaseView view))
            {
                view.DataContext = viewModel;
                view.Show();
            }
        }

        public void Close<TViewModel>()
        {
            if (_views.TryGetValue(typeof(TViewModel), out BaseView view))
            {
                view.Close();
            }
        }
    }
}
