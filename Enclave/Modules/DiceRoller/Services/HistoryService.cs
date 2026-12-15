using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Enclave.Modules.DiceRoller.Models;

namespace Enclave.Modules.DiceRoller.Services;

public sealed class HistoryService
{
    public const int EntryLimit = 500;

    private readonly HistoryStore _store;
    private readonly ObservableCollection<RollHistoryEntry> _entries = new();
    private readonly SemaphoreSlim _operationLock = new(1, 1);

    private bool _isInitialized;

    public ReadOnlyObservableCollection<RollHistoryEntry> Entries { get; }

    public event EventHandler? Cleared;

    public HistoryService(HistoryStore store)
    {
        ArgumentNullException.ThrowIfNull(store);

        _store = store;
        Entries = new ReadOnlyObservableCollection<RollHistoryEntry>(_entries);
    }

    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        await _operationLock.WaitAsync(cancellationToken);

        try
        {
            if (_isInitialized)
            {
                return;
            }

            var history = await _store.LoadAsync(cancellationToken);

            var entries = history.Entries
                .OrderByDescending(entry => entry.EventTime)
                .Take(EntryLimit)
                .ToArray();

            foreach (var entry in entries)
            {
                _entries.Add(entry);
            }

            _isInitialized = true;
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public Task AddAsync(
        RollHistoryEntry entry,
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        ArgumentNullException.ThrowIfNull(entry);
        cancellationToken.ThrowIfCancellationRequested();

        var index = 0;

        while (
            index < _entries.Count &&
            _entries[index].EventTime > entry.EventTime)
        {
            index++;
        }

        _entries.Insert(index, entry);

        while (_entries.Count > EntryLimit)
        {
            _entries.RemoveAt(_entries.Count - 1);
        }

        return SaveAsync(cancellationToken);
    }

    public Task ClearAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();
        cancellationToken.ThrowIfCancellationRequested();

        _entries.Clear();
        Cleared?.Invoke(this, EventArgs.Empty);

        return SaveAsync(cancellationToken);
    }

    public async Task SaveAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureInitialized();

        await _operationLock.WaitAsync(cancellationToken);

        try
        {
            var history = new RollHistoryFile
            {
                Entries = _entries.ToArray(),
            };

            await _store.SaveAsync(history, cancellationToken);
        }
        finally
        {
            _operationLock.Release();
        }
    }

    private void EnsureInitialized()
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException(
                "History must be loaded successfully before " +
                "it can be changed or saved.");
        }
    }
}