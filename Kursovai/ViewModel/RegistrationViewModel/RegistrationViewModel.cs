using System;
using System.Windows.Input;
using System.Windows.Media;
using Kursovai.Model;
using Kursovai.ViewModel.Navigation;
using System.Windows;
using Kursovai.ViewModel.HintAndPassword;
namespace Kursovai.ViewModel.RegistrationViewModel
{

    public class RegistrationViewModel : ViewModelBase
    {
        private User _user;
        private string? _validationMessage;
        private SolidColorBrush _validationMessageColor = Brushes.Red;
        private readonly string _passwordHint = "Введите пароль";
        private readonly string _passwordConfHint = "Введите пароль";
        private readonly string _loginHint = "Введите логин";

        public string? Login
        {
            get => _user.Login;
            set
            {
                if (_user.Login != value)
                {
                    _user.Login = value;
                    OnPropertyChanged(nameof(Login));
                    OnPropertyChanged(nameof(LoginHint));
                }
            }
        }

        public string? Password
        {
            get => _user.Password;
            set
            {
                if (_user.Password != value)
                {
                    _user.Password = value;
                    OnPropertyChanged(nameof(Password));
                    OnPropertyChanged(nameof(PasswordHint));
                }
            }
        }

        public string? PasswordConf
        {
            get => _user.PasswordConf;
            set
            {
                if (_user.PasswordConf != value)
                {
                    _user.PasswordConf = value;
                    OnPropertyChanged(nameof(PasswordConf));
                    OnPropertyChanged(nameof(PasswordConfHint));
                }
            }
        }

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
            private set
            {
                _validationMessageColor = value;
                OnPropertyChanged(nameof(ValidationMessageColor));
            }
        }

        public string LoginHint => string.IsNullOrWhiteSpace(Login) ? _loginHint : string.Empty;
        public string PasswordHint => string.IsNullOrWhiteSpace(Password) ? _passwordHint : string.Empty;
        public string PasswordConfHint => string.IsNullOrWhiteSpace(PasswordConf) ? _passwordConfHint : string.Empty;

        public ICommand CreateCommand { get; }
        public ICommand BackCommand { get; }
        private readonly UserRepository _userRepository;
        private readonly INavigationService _navigationService;
        public RegistrationViewModel(UserRepository userRepository, INavigationService navigationService)
        {
            _user = new User();
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            CreateCommand = new RelayCommand(async () => await OnCreate());
            BackCommand = new RelayCommand(async () => await OnBack());
        }

        private async Task OnCreate()
        {
            if (_user.IsValid(out string validationMessage))
            {
                bool userExists = await _userRepository.UserExistsAsync(_user.Login);
                if (userExists)
                {
                    ValidationMessage = "Пользователь с таким логином уже существует.";
                    ValidationMessageColor = Brushes.Red;
                    return;
                }
                _userRepository.CreateUser(_user);

                ValidationMessage = "Пользователь успешно создан.";
                ValidationMessageColor = Brushes.Green;
                await Task.Delay(2000);

                CloseRegistrationWindow();
                ShowEntranceWindow();
            }
            else
            {
                ValidationMessage = validationMessage;
                ValidationMessageColor = Brushes.Red;
                return;
            }
        }
        private async Task OnBack()
        {
            CloseRegistrationWindow();
            ShowEntranceWindow();
        }
        private void CloseRegistrationWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is Entrance registrationWindow)
                    {
                        registrationWindow.Close();
                        break;
                    }
                }
            });
        }
        private void ShowEntranceWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var entranceWindow = new Entrance();
                entranceWindow.Show();
            });
        }
    }
}
