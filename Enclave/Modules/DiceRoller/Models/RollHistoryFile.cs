namespace Enclave.Modules.DiceRoller.Models;

public sealed class RollHistoryFile
{
    public int SchemaVersion { get; init; } = 1;

    public required RollHistoryEntry[] Entries { get; init; }
}