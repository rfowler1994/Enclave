using System;
using System.Collections.Generic;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enclave.Modules;

namespace Enclave.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ModuleRegistry _registry;

    private readonly Dictionary<string, ViewModelBase> _moduleInstances = new(StringComparer.Ordinal);

    public IReadOnlyList<ModuleMenuItemViewModel> AvailableModules { get; }

    [ObservableProperty]
    public partial WorkspacePanelViewModel? OpenPanel { get; set; }

    public MainViewModel(ModuleRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _registry = registry;

        var menuItems = new List<ModuleMenuItemViewModel>();

        foreach (var definition in registry.Definitions)
        {
            menuItems.Add(new ModuleMenuItemViewModel(
                definition,
                NewModuleCommand));
        }

        AvailableModules = menuItems.AsReadOnly();
    }

    [RelayCommand]
    private void NewModule(string moduleId)
    {
        var definition = _registry.FindById(moduleId);

        if (definition is null)
        {
            Debug.WriteLine($"Undefined module: {moduleId}");
            return;
        }

        if (OpenPanel?.ModuleId == moduleId)
        {
            return;
        }

        if (!_moduleInstances.TryGetValue(moduleId, out var moduleContent))
        {
            moduleContent = definition.CreateViewModel();
            _moduleInstances.Add(moduleId, moduleContent);
        }

        OpenPanel = new WorkspacePanelViewModel(
        moduleId: definition.Id,
        title: definition.DisplayName,
        moduleContent: moduleContent,
        closeCommand: ClosePanelCommand);
    }

    [RelayCommand]
    private void ClosePanel(WorkspacePanelViewModel panel)
    {
        if (ReferenceEquals(OpenPanel, panel))
        {
            OpenPanel = null;
        }
    }
}

