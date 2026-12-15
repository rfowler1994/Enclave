using System;

namespace Enclave.Modules.DiceRoller.Models;

public sealed class RollHistoryEntry
{
    public required Guid Id { get; init; }

    public required DateTimeOffset EventTime { get; init; }

    public required string Formula { get; init; }

    public required RollMode RollMode { get; init; }

    // Outer Array is 1 for normal roll, 2 for advantage and disadvantage
    public required DiceGroupResult[][] Breakdown { get; init; }

    public required long FinalTotal { get; init; }


}