using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Kursovai.Model;
using Microsoft.EntityFrameworkCore;
namespace Kursovai.ViewModel.StartWeekViewModel
{
    public class StartWeekViewModel : ViewModelBase
    {
        private readonly CalendarViewModel _calendarViewModel;
        private DayOfWeek _selectedDay;

        public DayOfWeek SelectedDay
        {
            get => _selectedDay;
            set
            {
                _selectedDay = value;
                OnPropertyChanged(nameof(SelectedDay));
                _calendarViewModel.SetWeekStartDay(value);
            }
        }

        public ICommand CloseCommand { get; }
        public ICommand SelectDayCommand { get; }

        public StartWeekViewModel(CalendarViewModel calendarViewModel)
        {
            _calendarViewModel = calendarViewModel ?? throw new ArgumentNullException(nameof(calendarViewModel));

            SelectedDay = App.CurrentUser?.WeekStartDay ?? DayOfWeek.Monday;

            CloseCommand = new RelayCommand(Close);
            SelectDayCommand = new RelayCommand<DayOfWeek>(SelectDay);
        }

        private void SelectDay(DayOfWeek day)
        {
            SelectedDay = day;
        }

        private void Close()
        {
            try
            {
                if (App.CurrentUser == null)
                {
                    MessageBox.Show("Пользователь не авторизован", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                App.CurrentUser.WeekStartDay = SelectedDay;

                using (var context = new DiaryContext())
                {
                    var user = context.Users.Find(App.CurrentUser.UserId);
                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден в базе данных", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    user.WeekStartDay = SelectedDay;

                    int savedCount = context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                Debug.WriteLine($"Exception: {ex}");
            }
            finally
            {
                OnPropertyChanged(nameof(SelectedDay));
            }
        }
    }
}
