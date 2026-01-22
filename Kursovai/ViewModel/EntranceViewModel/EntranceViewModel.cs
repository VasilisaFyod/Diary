using System.Windows.Input;
using System.Windows;
using Kursovai.ViewModel.Navigation;
using System.Windows.Media;
using Kursovai.ViewModel.HintAndPassword;
using Kursovai.Model;

namespace Kursovai.ViewModel.EntranceViewModel
{
    public class EntranceViewModel : ViewModelBase
    {
        private string? _login;
        private string? _password;
        private readonly string _loginHint = "Введите логин";
        private readonly string _passwordHint = "Введите пароль";
        private string? _validationMessage;
        private SolidColorBrush _validationMessageColor = Brushes.Red;
        private readonly UserRepository _userRepository;
        private readonly INavigationService _navigationService;
        private readonly PasswordHasher _passwordHasher;

        public string? Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged(nameof(Login));
                OnPropertyChanged(nameof(LoginHint));
            }
        }

        public string? Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
                OnPropertyChanged(nameof(PasswordHint));
            }
        }

        public string LoginHint => string.IsNullOrWhiteSpace(Login) ? _loginHint : string.Empty;
        public string PasswordHint => string.IsNullOrWhiteSpace(Password) ? _passwordHint : string.Empty;

        public string? ValidationMessage
        {
            get => _validationMessage;
            set
            {
                _validationMessage = value;
                OnPropertyChanged(nameof(ValidationMessage));
            }
        }

        public SolidColorBrush ValidationMessageColor
        {
            get => _validationMessageColor;
            set
            {
                _validationMessageColor = value;
                OnPropertyChanged(nameof(ValidationMessageColor));
            }
        }

        public ICommand EntranceCommand { get; }
        public ICommand RegistrationCommand { get; }
        public ICommand CloseAppCommand { get; }

        public EntranceViewModel(UserRepository userRepository, INavigationService navigationService)
        {
            _userRepository = userRepository;
            _navigationService = navigationService;
            _passwordHasher = new PasswordHasher();
            EntranceCommand = new RelayCommand(OnEntrance);
            RegistrationCommand = new RelayCommand(OnRegistration);
            CloseAppCommand = new RelayCommand(OnClose);
        }

        private void OnClose()
        {
            Application.Current.Shutdown();
        }

        private void OnRegistration()
        {
            _navigationService.NavigateTo("Registration");
        }
        
        private async void OnEntrance()
        {
            try
            {
                var user = await _userRepository.GetUserByLoginAsync(Login);
                if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
                {
                    ValidationMessage = "Заполните все поля.";
                    ValidationMessageColor = Brushes.Red;
                    return;
                }
                if (user == null)
                {
                    ValidationMessage = "Пользователь с таким логином не найден";
                    ValidationMessageColor = Brushes.Red;
                    return;
                }

                if (!_passwordHasher.Validate(user.Password, Password))
                {
                    ValidationMessage = "Неверный пароль";
                    ValidationMessageColor = Brushes.Red;
                    return;
                }
                
                App.SetCurrentUser(user);
                ValidationMessage = "Успешный вход!";
                ValidationMessageColor = Brushes.Green;
                await Task.Delay(1000);

                var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                if (mainWindow != null)
                {
                    mainWindow.Effect = null;
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    foreach (Window window in Application.Current.Windows)
                    {
                        if (window is Entrance)
                        {
                            window.Close();
                            break;
                        }
                    }
                });

            }
            catch (Exception ex)
            {
                ValidationMessage = $"Ошибка входа: {ex.Message}";
                ValidationMessageColor = Brushes.Red;
            }
        }
    }
}
