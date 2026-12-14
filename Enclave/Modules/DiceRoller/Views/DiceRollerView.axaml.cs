using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Enclave.Modules.DiceRoller.ViewModels;

namespace Enclave.Modules.DiceRoller.Views;

public partial class DiceRollerView : UserControl
{
    public DiceRollerView()
    {
        InitializeComponent();

        // Generated buttons may not exist yet, so handle their presses at the host.
        DiceChoices.AddHandler(
            InputElement.PointerPressedEvent,
            DieButton_PointerPressed,
            RoutingStrategies.Tunnel);
    }

    private void DieButton_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsRightButtonPressed ||
            e.Source is not Control source)
        {
            return;
        }

        var button = source as Button ?? source.GetVisualAncestors().OfType<Button>().FirstOrDefault();

        if (button is null ||
            !button.Classes.Contains("die-choice") ||
            button.CommandParameter is not DieSelectionViewModel die ||
            DataContext is not DiceRollerViewModel viewModel)
        {
            return;
        }

        e.Handled = true;

        if (viewModel.RemoveDieCommand.CanExecute(die))
        {
            viewModel.RemoveDieCommand.Execute(die);
        }
    }
}
