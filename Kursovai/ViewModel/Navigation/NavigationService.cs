using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Effects;

namespace Kursovai.ViewModel.Navigation
{
    public class NavigationService : INavigationService
    {
        private readonly Frame _frame;
        public NavigationService(Frame frame)
        {
            _frame = frame ?? throw new ArgumentNullException(nameof(frame));
        }
        public NavigationService()
        {
            
        }

        public void NavigateTo(string pageKey)
        {
            Page page = null;
            Window window = null;

            try
            {
                switch (pageKey)
                {
                    case "Registration":
                        page = new Registration();
                        break;

                    default:
                        throw new ArgumentException($"Неизвестный ключ страницы: {pageKey}");
                }

                if (page != null)
                {
                    _frame.Navigate(page);
                }
                if (window != null)
                {
                    Navigate(window);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка навигации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
       
        private void Navigate(Window window)
        {
            window.Show();
            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = window;
        }
    }
}
