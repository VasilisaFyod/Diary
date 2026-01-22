using Kursovai.Model;
using Kursovai.ViewModel.HintAndPassword;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Kursovai.ViewModel
{
    public class CreateLogPasViewModel : ViewModelBase
    {
        private readonly UserRepository _userRepository;
        private string? _validationMessage;
        private SolidColorBrush _validationMessageColor = Brushes.Red;
        private readonly string _passwordHint = "Введите пароль";
        private readonly string _passwordConfHint = "Введите пароль";
        private readonly string _loginHint = "Введите логин";

        public User CurrentUser { get; private set; }

        public string? Login
        {
            get => CurrentUser.Login;
            set
            {
                if (CurrentUser.Login != value)
                {
                    CurrentUser.Login = value;
                    OnPropertyChanged(nameof(Login));
                    OnPropertyChanged(nameof(LoginHint));
                }
            }
        }

        public string? Password
        {
            get => CurrentUser.Password;
            set
            {
                if (CurrentUser.Password != value)
                {
                    CurrentUser.Password = value;
                    OnPropertyChanged(nameof(Password));
                    OnPropertyChanged(nameof(PasswordHint));
                }
            }
        }
        public string? PasswordConf
        {
            get => CurrentUser.PasswordConf;
            set
            {
                if (CurrentUser.PasswordConf != value)
                {
                    CurrentUser.PasswordConf = value;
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
        public Window CurrentWindow { get; set; }
        public string LoginHint => string.IsNullOrWhiteSpace(Login) ? _loginHint : string.Empty;
        public string PasswordHint => string.IsNullOrWhiteSpace(Password) && string.IsNullOrEmpty(CurrentUser.Password)? _passwordHint : string.Empty;
        public string PasswordConfHint => string.IsNullOrWhiteSpace(PasswordConf) ? _passwordConfHint : string.Empty;
        public ICommand UpdateCommand { get; }

        public CreateLogPasViewModel()
        {
            if (App.CurrentUser == null)
                throw new InvalidOperationException("Пользователь не аутентифицирован");
            CurrentUser = App.CurrentUser;
            Password = "";
            _userRepository = new UserRepository();
            UpdateCommand = new RelayCommand(async () => await OnUpdate());
            OnPropertyChanged(nameof(PasswordHint));
        }

        private async Task OnUpdate()
        {
            CurrentUser.PasswordConf = PasswordConf;
            if (!CurrentUser.IsValid(out string validationMessage))
            {
                ValidationMessage = validationMessage;
                ValidationMessageColor = Brushes.Red;
                return;
            }

            try
            {
                bool userExists = await _userRepository.UserExistsAsync(CurrentUser.Login);
                if (userExists && !string.Equals(CurrentUser.Login, App.CurrentUser.Login, StringComparison.Ordinal))
                {
                    ValidationMessage = "Пользователь с таким логином уже существует.";
                    ValidationMessageColor = Brushes.Red;
                    return;
                }

                await _userRepository.UpdateUserAsync(CurrentUser);

                ValidationMessage = "Данные успешно обновлены!";
                ValidationMessageColor = Brushes.Green;

                await Task.Delay(1000);
                CloseWindow();
            }
            catch (Exception ex)
            {
                ValidationMessage = $"Ошибка при обновлении: {ex.Message}";
                ValidationMessageColor = Brushes.Red;
            }
        }

        private void CloseWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window.Content is Frame frame && frame.Content is CreateLogPas)
                    {
                        window.Close();
                        return;
                    }

                    if (window.Content is CreateLogPas)
                    {
                        window.Close();
                        return;
                    }
                }

                var windowToClose = Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(w => w.DataContext == this);

                windowToClose?.Close();
            });
        }
    }
}