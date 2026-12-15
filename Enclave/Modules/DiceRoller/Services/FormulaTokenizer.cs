using System;
using System.Collections.Generic;
using System.Linq;

namespace Enclave.Modules.DiceRoller.Services;

internal enum TokenKind
{
    Number,
    Die,
    Plus,
    Minus,
    LeftParenthesis,
    RightParenthesis,
    End,
}

internal readonly record struct Token(
    TokenKind Kind,
    string Text,
    int Position);

internal static class FormulaTokenizer
{
    internal static Token[] Tokenize(string formula)
    {
        ArgumentNullException.ThrowIfNull(formula);

        // All whitespace is insignificant in formulas.
        formula = new string(
            formula.Where(character => !char.IsWhiteSpace(character)).ToArray());

        var tokens = new List<Token>();
        var position = 0;

        while (position < formula.Length)
        {
            var current = formula[position];

            // Consume a complete integer.
            if (char.IsAsciiDigit(current))
            {
                var start = position;

                while (
                    position < formula.Length &&
                    char.IsAsciiDigit(formula[position]))
                {
                    position++;
                }

                tokens.Add(new Token(
                    TokenKind.Number,
                    formula[start..position],
                    start));

                continue;
            }

            var kind = current switch
            {
                'd' or 'D' => TokenKind.Die,
                '+' => TokenKind.Plus,
                '-' => TokenKind.Minus,
                '(' => TokenKind.LeftParenthesis,
                ')' => TokenKind.RightParenthesis,

                _ => throw new FormatException(
                    $"Unexpected character '{current}' " +
                    $"at position {position + 1}."),
            };

            tokens.Add(new Token(
                kind,
                current.ToString(),
                position));

            position++;
        }

        tokens.Add(new Token(
            TokenKind.End,
            string.Empty,
            formula.Length));

        return tokens.ToArray();
    }
}