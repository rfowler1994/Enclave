using System;
using System.Collections.Generic;

namespace Enclave.Modules;

/// <summary>
/// Holds the available module definitions, separate from open panels and instances.
/// </summary>
public sealed class ModuleRegistry
{
    private readonly Dictionary<string, ModuleDefinition> _definitions = new(StringComparer.Ordinal);

    public IReadOnlyCollection<ModuleDefinition> Definitions => _definitions.Values;

    public void Register(ModuleDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (!_definitions.TryAdd(definition.Id, definition))
        {
            throw new ArgumentException(
                $"A module with ID '{definition.Id}' is already registered.",
                nameof(definition));
        }
    }

    /// <summary>
    /// Returns null when no module is registered with the requested ID.
    /// </summary>
    public ModuleDefinition? FindById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        _definitions.TryGetValue(id, out var definition);
        return definition;
    }
}
