using System;
using Enclave.Modules.DiceRoller.Models;

namespace Enclave.Modules.DiceRoller.Services;

public sealed class FormulaParser
{
    public RollExpression Parse(string formula)
    {
        var tokens = FormulaTokenizer.Tokenize(formula);
        return new Parser(tokens).Parse();
    }

    private sealed class Parser
    {
        private readonly Token[] _tokens;
        private int _position;

        private Token Current => _tokens[_position];

        public Parser(Token[] tokens)
        {
            _tokens = tokens;
        }

        public RollExpression Parse()
        {
            var expression = ParseExpression();

            Expect(
                TokenKind.End,
                "Expected an operator or the end of the formula");

            return expression;
        }

        private RollExpression ParseExpression()
        {
            var expression = ParseUnary();

            while (Current.Kind is TokenKind.Plus or TokenKind.Minus)
            {
                var operation = Take();
                var right = ParseUnary();

                expression = new BinaryExpression(
                    expression,
                    operation.Kind == TokenKind.Plus
                        ? BinaryOperator.Add
                        : BinaryOperator.Subtract,
                    right);
            }

            return expression;
        }

        private RollExpression ParseUnary()
        {
            if (Current.Kind is TokenKind.Plus or TokenKind.Minus)
            {
                var operation = Take();

                return new UnaryExpression(
                    operation.Kind == TokenKind.Plus
                        ? UnaryOperator.Positive
                        : UnaryOperator.Negative,
                    ParseUnary());
            }

            return ParsePrimary();
        }

        private RollExpression ParsePrimary()
        {
            if (Current.Kind == TokenKind.LeftParenthesis)
            {
                Take();

                var expression = ParseExpression();

                Expect(
                    TokenKind.RightParenthesis,
                    "Expected ')'");

                return expression;
            }

            if (Current.Kind == TokenKind.Die)
            {
                Take();

                return new DiceExpression(
                    1,
                    ReadDieSize());
            }

            if (Current.Kind == TokenKind.Number)
            {
                var number = Take();

                if (Current.Kind == TokenKind.Die)
                {
                    Take();

                    return new DiceExpression(
                        ReadPositiveInt(number, "Dice count"),
                        ReadDieSize());
                }

                if (!long.TryParse(number.Text, out var value))
                {
                    throw Error(
                        number,
                        "Constant exceeds the supported integer range");
                }

                return new ConstantExpression(value);
            }

            throw Error(
                Current,
                "Expected a number, dice expression, or '('");
        }

        private int ReadDieSize()
        {
            var number = Expect(
                TokenKind.Number,
                "Expected a die size after 'd'");

            return ReadPositiveInt(number, "Die size");
        }

        private static int ReadPositiveInt(Token token, string description)
        {
            if (!int.TryParse(token.Text, out var value) || value < 1)
            {
                throw Error(
                    token,
                    $"{description} must be between 1 and {int.MaxValue}");
            }

            return value;
        }

        private Token Take()
        {
            var token = Current;

            if (token.Kind != TokenKind.End)
            {
                _position++;
            }

            return token;
        }

        private Token Expect(TokenKind kind, string message)
        {
            if (Current.Kind != kind)
            {
                throw Error(Current, message);
            }

            return Take();
        }

        private static FormatException Error(Token token, string message)
        {
            return new FormatException(
                $"{message} at position {token.Position + 1}.");
        }
    }
}