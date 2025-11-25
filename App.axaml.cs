using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using StudentPayment.AvaloniaClient.Services;
using StudentPayment.AvaloniaClient.ViewModels;
using StudentPayment.AvaloniaClient.Views;

namespace StudentPayment.AvaloniaClient;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var apiClient = StudentPaymentApiClient.CreateDefault();
            var loginVm = new LoginWindowViewModel(apiClient);
            var loginWindow = new LoginWindow
            {
                DataContext = loginVm
            };

            loginVm.LoginCompleted += (sender, success) =>
            {
                if (success)
                {
                    // Execute on UI thread
                    Dispatcher.UIThread.Post(() =>
                    {
                        try
                        {
                            var mainVm = new MainWindowViewModel(apiClient);
                            var mainWindow = new MainWindow
                            {
                                DataContext = mainVm,
                                WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterScreen
                            };
                            
                            desktop.MainWindow = mainWindow;
                            mainWindow.Show();
                            mainWindow.Activate();
                            loginWindow.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка при открытии главного окна: " + ex.Message);
                        }
                    });
                }
            };

            desktop.MainWindow = loginWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
