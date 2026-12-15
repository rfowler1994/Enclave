namespace Enclave.Modules.DiceRoller.Models;

public abstract record RollExpression;

public sealed record ConstantExpression(long Value) : RollExpression;

public sealed record DiceExpression(int Count, int Sides) : RollExpression;

public sealed record UnaryExpression(UnaryOperator Operator, RollExpression Operand) : RollExpression;

public sealed record BinaryExpression(RollExpression Left, BinaryOperator Operator, RollExpression Right) : RollExpression;

public enum UnaryOperator
{
    Positive,
    Negative,
}

public enum BinaryOperator
{
    Add,
    Subtract,
}

