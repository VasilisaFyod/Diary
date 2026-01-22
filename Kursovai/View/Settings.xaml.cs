using Kursovai.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
//< Button Style = "{StaticResource SettingsButtonStyle}" > Тема </ Button >
namespace Kursovai
{
    public partial class Settings : Page
    {
        private Window _startWeekWindow;
        private readonly CalendarViewModel _calendarViewModel;

        public Settings(CalendarViewModel calendarViewModel)
        {
            InitializeComponent();
            _calendarViewModel = calendarViewModel;
        }

        private void StartWeekButton_Click(object sender, RoutedEventArgs e)
        {

            var parentWindow = Window.GetWindow(this);
            if (parentWindow == null) return;

            parentWindow.Effect = new BlurEffect { Radius = 10 };

            _startWeekWindow = new Window
            {
                Content = new StartWeek(_calendarViewModel),
                Owner = parentWindow,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 500,
                Height = 500,
                ResizeMode = ResizeMode.NoResize
            };

            _startWeekWindow.Closed += (s, args) =>
            {
                parentWindow.Effect = null;
            };

            _startWeekWindow.ShowDialog();
        }
        private void SecurityButton_Click(object sender, RoutedEventArgs e)
        {

            var parentWindow = Window.GetWindow(this);
            if (parentWindow == null) return;

            parentWindow.Effect = new BlurEffect { Radius = 10 };

            _startWeekWindow = new Window
            {
                Content = new CreateLogPas(),
                Owner = parentWindow,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Width = 500,
                Height = 700,
                ResizeMode = ResizeMode.NoResize
            };

            _startWeekWindow.Closed += (s, args) =>
            {
                parentWindow.Effect = null;
            };

            _startWeekWindow.ShowDialog();
        }
    }
}