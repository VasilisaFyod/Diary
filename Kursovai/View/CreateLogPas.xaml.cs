using Kursovai.ViewModel;
using Kursovai.ViewModel.RegistrationViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для Entrance.xaml
    /// </summary>
    public partial class CreateLogPas : Page
    {
        public CreateLogPas()
        {
            InitializeComponent();
            var vm = new CreateLogPasViewModel();
            vm.CurrentWindow = Window.GetWindow(this);
            DataContext = vm;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CreateLogPasViewModel vm)
            {
                vm.Password = PasswordBox.Password;
            }
        }

        private void PasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is CreateLogPasViewModel vm)
            {
                vm.Password = PasswordTextBox.Text;
            }
        }
        private void PasswordBox_ConfirmPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CreateLogPasViewModel vm)
            {
                vm.PasswordConf = ConfirmPasswordBox.Password;
            }
        }

        private void ConfirmPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is CreateLogPasViewModel vm)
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

                if (DataContext is CreateLogPasViewModel vm)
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

                if (DataContext is CreateLogPasViewModel vm)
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

                if (DataContext is CreateLogPasViewModel vm)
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

                if (DataContext is CreateLogPasViewModel vm)
                {
                    vm.PasswordConf = ConfirmPasswordBox.Password;
                }
            }
        }
    }
}
