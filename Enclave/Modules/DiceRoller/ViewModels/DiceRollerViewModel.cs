using CommunityToolkit.Mvvm.ComponentModel;
using Enclave.ViewModels;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Enclave.Modules.DiceRoller.ViewModels;

public partial class DiceRollerViewModel : ViewModelBase
{
    [ObservableProperty]
    private int _d4DisplayValue = 4;
    [ObservableProperty]
    private int _d6DisplayValue = 6;
    [ObservableProperty]
    private int _d8DisplayValue = 8;
    [ObservableProperty]
    private int _d10DisplayValue = 10;
    [ObservableProperty]
    private int _d12DisplayValue = 12;
    [ObservableProperty]
    private int _d20DisplayValue = 20;
    [ObservableProperty]
    private int _d100DisplayValue = 100;

}

