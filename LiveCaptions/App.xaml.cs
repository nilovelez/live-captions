using System.Windows;
using LiveCaptions.Services;
using LiveCaptions.ViewModels;

namespace LiveCaptions;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var appSettingsService = new AppSettingsService();
        appSettingsService.Load();

        var speechService = new SpeechRecognitionService();
        var audioInputMonitor = new AudioInputMonitor();
        var viewModel = new MainViewModel(speechService, audioInputMonitor, appSettingsService);

        var mainWindow = new MainWindow
        {
            DataContext = viewModel
        };

        mainWindow.Closed += (_, _) =>
        {
            viewModel.Dispose();
            audioInputMonitor.Dispose();
        };

        mainWindow.Show();
        Current.MainWindow = mainWindow;
    }
}
