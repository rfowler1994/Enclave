using System;
using System.Collections.Generic;
using Enclave.Modules.DiceRoller.Models;

namespace Enclave.Modules.DiceRoller.Services;

public sealed class FormulaEvaluator
{
    public (long Total, DiceGroupResult[] Breakdown) Evaluate(RollExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var breakdown = new List<DiceGroupResult>();
        var total = EvaluateExpression(expression, breakdown);

        return (total, breakdown.ToArray());
    }

    private static long EvaluateExpression(RollExpression expression, List<DiceGroupResult> breakdown)
    {
        return expression switch
        {
            ConstantExpression constant => constant.Value,
            DiceExpression dice => RollDice(dice, breakdown),
            UnaryExpression unary => EvaluateUnary(unary, breakdown),
            BinaryExpression binary => EvaluateBinary(binary, breakdown),

            _ => throw new ArgumentException(
                "Unsupported expression type.",
                nameof(expression)),
        };
    }

    private static long EvaluateUnary(UnaryExpression expression, List<DiceGroupResult> breakdown)
    {
        var value = EvaluateExpression(expression.Operand, breakdown);

        return expression.Operator switch
        {
            UnaryOperator.Positive => value,
            UnaryOperator.Negative => checked(-value),

            _ => throw new ArgumentOutOfRangeException(
                nameof(expression.Operator)),
        };
    }

    private static long EvaluateBinary(BinaryExpression expression, List<DiceGroupResult> breakdown)
    {
        var left = EvaluateExpression(expression.Left, breakdown);
        var right = EvaluateExpression(expression.Right, breakdown);

        return expression.Operator switch
        {
            BinaryOperator.Add => checked(left + right),
            BinaryOperator.Subtract => checked(left - right),

            _ => throw new ArgumentOutOfRangeException(
                nameof(expression.Operator)),
        };
    }

    private static long RollDice(
        DiceExpression dice,
        List<DiceGroupResult> breakdown)
    {
        if (dice.Count < 1 || dice.Sides < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dice),
                "Dice count and sides must be positive.");
        }

        var results = new int[dice.Count];
        long total = 0;

        for (var i = 0; i < results.Length; i++)
        {
            results[i] = (int)Random.Shared.NextInt64(
                1,
                (long)dice.Sides + 1);

            total += results[i];
        }

        breakdown.Add(new DiceGroupResult
        {
            Sides = dice.Sides,
            Results = results,
        });

        return total;
    }
}