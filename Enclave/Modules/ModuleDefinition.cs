using System;
using Enclave.ViewModels;

namespace Enclave.Modules;

/// <summary>
/// Describes an available module without creating a running instance.
/// </summary>
public sealed class ModuleDefinition
{
    private readonly Func<ViewModelBase> _createViewModel;

    public string Id { get; }
    public string DisplayName { get; }

    public ModuleDefinition(string id, string displayName, Func<ViewModelBase> createViewModel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentNullException.ThrowIfNull(createViewModel);

        Id = id;
        DisplayName = displayName;
        _createViewModel = createViewModel;
    }

    /// <summary>
    /// Creates a fresh view model. The workspace decides when a new instance is needed.
    /// </summary>
    public ViewModelBase CreateViewModel() => _createViewModel();
}
