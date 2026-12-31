using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PatientTracker.ViewModels;
using PatientTracker.Views;
using System;

namespace PatientTracker;

public partial class App : Application
{
  public override void Initialize()
  {
    Console.WriteLine("App initialize");
    AvaloniaXamlLoader.Load(this);
  }

  public override void OnFrameworkInitializationCompleted()
  {
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
      desktop.MainWindow = new MainWindow
      {
        DataContext = new MainViewModel(),
      };
    }

    base.OnFrameworkInitializationCompleted();
  }
}
