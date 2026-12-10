using System;
using System.Windows.Input;
using Enclave.Modules;

namespace Enclave.ViewModels;

/// <summary>
/// Presents a module definition as a choice in the module picker.
/// </summary>
public sealed class ModuleMenuItemViewModel : ViewModelBase
{
    public string ModuleId { get; }
    public string DisplayName { get; }
    public ICommand OpenCommand { get; }

    public ModuleMenuItemViewModel(ModuleDefinition definition, ICommand openCommand)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(openCommand);

        ModuleId = definition.Id;
        DisplayName = definition.DisplayName;
        OpenCommand = openCommand;
    }
}
