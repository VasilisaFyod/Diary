using Kursovai.ViewModel;

namespace Kursovai.Model
{
    public class CalendarDay : ViewModelBase
    {
        private int _dayNumber;
        private bool _isToday;
        private bool _isEmpty;

        public int DayNumber
        {
            get => _dayNumber;
            set
            {
                _dayNumber = value;
                OnPropertyChanged(nameof(DayNumber));
            }
        }

        public bool IsToday
        {
            get => _isToday;
            set
            {
                _isToday = value;
                OnPropertyChanged(nameof(IsToday));
            }
        }

        public bool IsEmpty
        {
            get => _isEmpty;

            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }
}