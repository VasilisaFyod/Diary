using System.Windows;
using System.Windows.Controls;
using Kursovai.ViewModel.RegistrationViewModel;
using Kursovai.ViewModel.Navigation;
using System.Windows.Media.Imaging;
using Kursovai.ViewModel.HintAndPassword;
namespace Kursovai
{
    public partial class Registration : Page
    {
        public Registration()
        {
            InitializeComponent(); 
            var userRepository = new UserRepository();

            var navigationService = new NavigationService();

            DataContext = new RegistrationViewModel(userRepository, navigationService);
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                vm.Password = PasswordBox.Password;
            }
        }

        private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                vm.Password = PasswordTextBox.Text;
            }
        }

        private void PasswordBox_ConfirmPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                vm.PasswordConf = ConfirmPasswordBox.Password;
            }
        }

        private void ConfirmPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is RegistrationViewModel vm)
            {
                vm.PasswordConf = ConfirmPasswordTextBox.Text;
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

                if (DataContext is RegistrationViewModel vm)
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

                if (DataContext is RegistrationViewModel vm)
                {
                    vm.Password = PasswordBox.Password;
                }
            }
        }

        private void ToggleConfirmPasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            if (ConfirmPasswordTextBox.Visibility == Visibility.Collapsed)
            {
                ConfirmPasswordTextBox.Text = ConfirmPasswordBox.Password;
                ConfirmPasswordTextBox.Visibility = Visibility.Visible;
                ConfirmPasswordBox.Visibility = Visibility.Collapsed;
                ConfirmPasswordVisibilityImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Entrance/open.png"));

                if (DataContext is RegistrationViewModel vm)
                {
                    vm.PasswordConf = ConfirmPasswordTextBox.Text;
                }
            }
            else
            {
                ConfirmPasswordBox.Password = ConfirmPasswordTextBox.Text;
                ConfirmPasswordBox.Visibility = Visibility.Visible;
                ConfirmPasswordTextBox.Visibility = Visibility.Collapsed;
                ConfirmPasswordVisibilityImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Entrance/close.png"));

                if (DataContext is RegistrationViewModel vm)
                {
                    vm.PasswordConf = ConfirmPasswordBox.Password;
                }
            }
        }
    }
}
