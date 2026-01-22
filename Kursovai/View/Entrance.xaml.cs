using Kursovai.ViewModel.EntranceViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Kursovai.ViewModel.Navigation;
using Kursovai.ViewModel.HintAndPassword;
namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для Entrance1.xaml
    /// </summary>
    public partial class Entrance : Window
    {
        public Entrance()
        {
            InitializeComponent();

            var userRepository = new UserRepository();
            var navigationService = new NavigationService(Registration);
            DataContext = new EntranceViewModel(userRepository, navigationService);
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is EntranceViewModel vm)
            {
                vm.Password = PasswordBox.Password;
            }
        }
        private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is EntranceViewModel vm)
            {
                vm.Password = PasswordTextBox.Text;
            }
        }
        private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordTextBox.Visibility == Visibility.Collapsed)
            {
                PasswordTextBox.Text = PasswordBox.Password;
                PasswordTextBox.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordVisibilityImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Entrance/open.png"));

                if (DataContext is EntranceViewModel vm)
                {
                    vm.Password = PasswordTextBox.Text;
                }
            }
            else
            {
                PasswordBox.Password = PasswordTextBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordTextBox.Visibility = Visibility.Collapsed;
                PasswordVisibilityImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Entrance/close.png"));

                if (DataContext is EntranceViewModel vm)
                {
                    vm.Password = PasswordBox.Password;
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

      
    }
}
