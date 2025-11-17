using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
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
            var mainVm = new MainWindowViewModel(apiClient);

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
