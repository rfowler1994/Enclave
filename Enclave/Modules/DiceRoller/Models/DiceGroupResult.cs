namespace Enclave.Modules.DiceRoller.Models;

public sealed class DiceGroupResult
{
    public required int Sides { get; init; }

    public required int[] Results { get; init; }
}