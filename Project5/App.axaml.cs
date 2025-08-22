using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Project5.Controller;

namespace Project5;

public partial class App : Application
{
    public override void Initialize()
    {
        Project5App.Initialize();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
            //desktop.Startup += (sender, e) => 
            desktop.Exit += (sender, e) => Project5App.Shutdown();
        }
        base.OnFrameworkInitializationCompleted();
    }
}