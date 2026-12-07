
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mouse.Shared.DTO
{
    public class MouseDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _color;
        private int _age;
        private double _weight;
        private bool _isVaccinated;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        public int ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Color
        {
            get { return _color; }
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (_age != value)
                {
                    _age = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (_weight != value)
                {
                    _weight = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsVaccinated
        {
            get { return _isVaccinated; }
            set
            {
                if (_isVaccinated != value)
                {
                    _isVaccinated = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
