using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Enclave.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Enclave!";
    
    [RelayCommand]
    private void NewModule(string moduleName)
    {
        Debug.WriteLine($"{moduleName}");
    }
}

