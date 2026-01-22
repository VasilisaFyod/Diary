using Kursovai.ViewModel.StartWeekViewModel;
using System.Windows;
using System.Windows.Controls;
using Kursovai.ViewModel;
namespace Kursovai
{
    public partial class StartWeek : Page
    {
        public StartWeek(CalendarViewModel calendarViewModel)
        {
            InitializeComponent();

            if (calendarViewModel == null)
                throw new ArgumentNullException(nameof(calendarViewModel));

            DataContext = new StartWeekViewModel(calendarViewModel);
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {

            Window.GetWindow(this)?.Close();
        }
    }
}