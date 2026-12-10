using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Input;
using Enclave.Modules;

namespace Enclave.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ModuleRegistry _registry;

    private readonly Dictionary<string, ViewModelBase> _moduleInstances = new(StringComparer.Ordinal);

    public IReadOnlyList<ModuleMenuItemViewModel> AvailableModules { get; }

    public ObservableCollection<WorkspacePanelViewModel> OpenPanels { get; } = new();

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

        foreach (var openPanel in OpenPanels)
        {
            if (openPanel.ModuleId == moduleId)
                return;
        }

        if (!_moduleInstances.TryGetValue(moduleId, out var moduleContent))
        {
            moduleContent = definition.CreateViewModel();
            _moduleInstances.Add(moduleId, moduleContent);
        }

        var offset = 24 + OpenPanels.Count * 48;

        OpenPanels.Add(new WorkspacePanelViewModel(
            moduleId: definition.Id,
            title: definition.DisplayName,
            moduleContent: moduleContent,
            closeCommand: ClosePanelCommand)
        {
            X = offset,
            Y = offset,
        });
    }

    [RelayCommand]
    private void ClosePanel(WorkspacePanelViewModel panel)
    {
        OpenPanels.Remove(panel);
    }
}

