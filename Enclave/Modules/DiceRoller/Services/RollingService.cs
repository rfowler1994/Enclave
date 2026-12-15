using System;
using Enclave.Modules.DiceRoller.Models;

namespace Enclave.Modules.DiceRoller.Services;

public sealed class RollingService
{
    private readonly FormulaParser _parser = new();
    private readonly FormulaEvaluator _evaluator = new();

    public RollHistoryEntry Roll(string formula, RollMode mode)
    {
        var attemptCount = mode switch
        {
            RollMode.Normal => 1,
            RollMode.Advantage or RollMode.Disadvantage => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(mode)),
        };

        var expression = _parser.Parse(formula);

        var breakdown = new DiceGroupResult[attemptCount][];
        var totals = new long[attemptCount];

        for (var i = 0; i < attemptCount; i++)
        {
            var attempt = _evaluator.Evaluate(expression);

            breakdown[i] = attempt.Breakdown;
            totals[i] = attempt.Total;
        }

        var finalTotal = totals[0];

        if (attemptCount == 2)
        {
            finalTotal = mode == RollMode.Advantage
                ? Math.Max(totals[0], totals[1])
                : Math.Min(totals[0], totals[1]);
        }

        return new RollHistoryEntry
        {
            Id = Guid.NewGuid(),
            EventTime = DateTimeOffset.UtcNow,
            Formula = formula,
            RollMode = mode,
            Breakdown = breakdown,
            FinalTotal = finalTotal,
        };
    }
}