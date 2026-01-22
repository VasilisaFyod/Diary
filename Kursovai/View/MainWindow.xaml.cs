using Kursovai.Model;
using Kursovai.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Effects;

namespace Kursovai
{
    public partial class MainWindow : Window
    {
        private Entrance _loginWindow;
        private readonly DiaryContext _dbContext = new DiaryContext();
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Main());

            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            App.ClearCurrentUser();
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            ShowLoginWindow();
        }

        private void ShowLoginWindow()
        {
            this.Effect = new BlurEffect { Radius = 10 };

            _loginWindow = new Entrance
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            _loginWindow.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Calendar());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Find());
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            var calendarViewModel = new CalendarViewModel(); 

            if (MainFrame == null)
            {
                MessageBox.Show("Ошибка навигации: MainFrame не найден");
                return;
            }

            try
            {
                var settingsPage = new Settings(calendarViewModel);
                MainFrame.Navigate(settingsPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии настроек: {ex.Message}");
            }
        }

        private void Button_Click3(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Main());
        }

        public void addEntity(DateTime selectedDate)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для создания записи необходимо войти в систему");
                return;
            }

            var page = new createEntitiy(Entities, selectedDate);
            Entities.Navigate(page);
        }
        public void NavigateToEditEntry(Entry entry)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для редактирования записи необходимо войти в систему");
                return;
            }

            var page = new createEntitiy(Entities, entry);
            Entities.Navigate(page);
        }
        public void selectEntities(DateTime selectedDate)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для создания записи необходимо войти в систему");
                return;
            }

            var page = new SelectEntities(selectedDate);
            Entities.Navigate(page);
        }
        public void NavigateToMain()
        {
            Entities.Content = null;
            MainFrame.Navigate(new Main());
        }
        public void NavigateToCalendar()
        {
            Entities.Content = null;
            MainFrame.Navigate(new Calendar());
        }
        public void Button_ClickEntrance()
        {
            MainFrame.Navigate(new Main());
        }
    }
}