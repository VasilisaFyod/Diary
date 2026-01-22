using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using Kursovai.Model;
using System.Globalization;
namespace Kursovai.ViewModel
{
    public class CalendarViewModel : ViewModelBase
    {
        private DateTime _currentDate;
        private DayOfWeek _weekStartDay;
        public ObservableCollection<string> DayNames { get; } = new ObservableCollection<string>();
        public ObservableCollection<CalendarDay> Days { get; } =
            new ObservableCollection<CalendarDay>();

        private string _currentMonthYear;
        public string CurrentMonthYear
        {
            get => _currentMonthYear;
            set
            {
                _currentMonthYear = value;
                OnPropertyChanged(nameof(CurrentMonthYear));
            }
        }

        public ICommand NextMonthCommand { get; }
        public ICommand PrevMonthCommand { get; }
        public ICommand SelectDateCommand { get; }


        public CalendarViewModel()
        {
            _weekStartDay = App.CurrentUser?.WeekStartDay ?? DayOfWeek.Monday;
            UpdateDayNames();
            _currentDate = DateTime.Today;
            CurrentMonthYear = FormatMonthYear(_currentDate);

            NextMonthCommand = new RelayCommand(NextMonth);
            PrevMonthCommand = new RelayCommand(PrevMonth);
            SelectDateCommand = new RelayCommand<CalendarDay>(day =>
            {
                if (!day.IsEmpty && Application.Current.MainWindow is MainWindow mainWindow)
                {
                    DateTime selectedDate = new DateTime(_currentDate.Year, _currentDate.Month, day.DayNumber);
                    mainWindow.selectEntities(selectedDate);
                }
            });

            GenerateCalendar();
        }
        private void UpdateDayNames()
        {
            DayNames.Clear();
            string[] dayNames = {"Вс", "Пн", "Вт", "Ср", "Чт", "Пт", "Сб"};
            for (int i = (int)_weekStartDay; i < dayNames.Length; i++)
            {
                DayNames.Add(dayNames[i].Substring(0, 2)); 
            }
            for (int i = 0; i < (int)_weekStartDay; i++)
            {
                DayNames.Add(dayNames[i].Substring(0, 2));
            }
        }
        private string FormatMonthYear(DateTime date)
        {
           
            return $"{date.Year} г. {GetRussianMonthName(date.Month)}";
        }

        private string GetRussianMonthName(int month)
        {
            string[] monthNames = new[]
            {
        "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
        "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
    };
            return monthNames[month - 1];
        }

        private void GenerateCalendar()
        {
            Days.Clear();

            DateTime firstDayOfMonth = new DateTime(_currentDate.Year, _currentDate.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(_currentDate.Year, _currentDate.Month);

            int firstDayOfWeek = ((int)firstDayOfMonth.DayOfWeek - (int)_weekStartDay + 7) % 7;

            for (int i = 0; i < firstDayOfWeek; i++)
            {
                Days.Add(new CalendarDay { IsEmpty = true });
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                bool isToday = day == DateTime.Today.Day &&
                              _currentDate.Month == DateTime.Today.Month &&
                              _currentDate.Year == DateTime.Today.Year;

                Days.Add(new CalendarDay
                {
                    DayNumber = day,
                    IsToday = isToday
                });
            }

            while (Days.Count % 7 != 0)
            {
                Days.Add(new CalendarDay { IsEmpty = true });
            }

        }
        public void SetWeekStartDay(DayOfWeek startDay)
        {
            if (_weekStartDay != startDay)
            {
                _weekStartDay = startDay;
                UpdateDayNames();
                GenerateCalendar();

                if (App.CurrentUser != null)
                {
                    using (var context = new DiaryContext())
                    {
                        var user = context.Users.Find(App.CurrentUser.UserId);
                        if (user != null)
                        {
                            user.WeekStartDay = startDay;
                            context.SaveChanges();
                            App.CurrentUser.WeekStartDay = startDay; 
                        }
                    }
                }
            }
        }
        private void NextMonth()
        {
            _currentDate = _currentDate.AddMonths(1);
            UpdateCalendar();
        }

        private void PrevMonth()
        {
            _currentDate = _currentDate.AddMonths(-1);
            UpdateCalendar();
        }

        private void UpdateCalendar()
        {
            CurrentMonthYear = FormatMonthYear(_currentDate); 
            GenerateCalendar();
        }
    }
}

