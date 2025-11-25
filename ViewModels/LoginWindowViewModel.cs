using System.Threading.Tasks;
using System.Windows.Input;
using StudentPayment.AvaloniaClient.Models;
using StudentPayment.AvaloniaClient.Services;

namespace StudentPayment.AvaloniaClient.ViewModels;

public class LoginWindowViewModel : ObservableObject
{
    private readonly StudentPaymentApiClient _api;
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string? _errorMessage;
    private bool _isLoading;

    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            SetProperty(ref _errorMessage, value);
            OnPropertyChanged(nameof(HasErrorMessage));
        }
    }

    public bool HasErrorMessage => !string.IsNullOrEmpty(_errorMessage);

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }

    public event EventHandler<bool>? LoginCompleted;

    public LoginWindowViewModel(StudentPaymentApiClient api)
    {
        _api = api;
        LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => !IsLoading);
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var loginViewModel = new LoginViewModel
            {
                Login = Login,
                Password = Password
            };

            await _api.LoginAsync(loginViewModel);
            LoginCompleted?.Invoke(this, true);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка авторизации: " + ex.Message;
            LoginCompleted?.Invoke(this, false);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

