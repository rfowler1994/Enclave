using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Enclave.ViewModels;
using Enclave.Views;
using Enclave.Modules;
using Enclave.Modules.DiceRoller.ViewModels;

namespace Enclave;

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
            var registry = new ModuleRegistry();

            registry.Register(new ModuleDefinition(
                id: "Dice",
                displayName: "Dice Roller",
                createViewModel: () => new DiceRollerViewModel()));

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(registry),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}