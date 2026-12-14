using CommunityToolkit.Mvvm.ComponentModel;
using Enclave.ViewModels;

namespace Enclave.Modules.DiceRoller.ViewModels;

public partial class DieSelectionViewModel : ViewModelBase
{
    public int Sides { get; }
    public string Label => $"d{Sides}";
    public string IconPath => $"/Assets/Icons/Dice/d{Sides}.svg";
    public string AutomationName { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSelected))]
    [NotifyPropertyChangedFor(nameof(ToolTip))]
    private int _count;

    public bool IsSelected => Count > 0;
    public string ToolTip => $"{Label} - {Count} selected";

    public DieSelectionViewModel(int sides, string sideName)
    {
        Sides = sides;
        AutomationName = $"Roll {sideName}-sided die";
    }
}
