using System;
using Avalonia.Controls;

namespace Enclave.Modules.DiceRoller.Views;

public partial class DiceRollerView : UserControl
{
    public DiceRollerView()
    {
        InitializeComponent();

        Loaded += (_, _) => UpdateDiceLayout();
    }

    private void DiceArea_SizeChanged(
        object? sender,
        SizeChangedEventArgs e)
    {
        UpdateDiceLayout();
    }

    private void UpdateDiceLayout()
    {
        var availableWidth = DiceArea.Bounds.Width;
        var availableHeight = DiceArea.Bounds.Height;
        var buttonCount = FullDice.Children.Count;

        if (buttonCount == 0)
            return;

        // All buttons share the dimensions supplied by the local style.
        var firstButton = FullDice.Children[0];
        var buttonWidth = firstButton.Width;
        var buttonHeight = firstButton.Height;

        // Styles or layout may not be ready during early initialization.
        if (!double.IsFinite(buttonWidth) ||
            !double.IsFinite(buttonHeight) ||
            buttonWidth <= 0 ||
            buttonHeight <= 0)
        {
            return;
        }

        FullDice.ItemWidth = buttonWidth;
        FullDice.ItemHeight = buttonHeight;

        var horizontalGap = FullDice.ItemSpacing;
        var verticalGap = FullDice.LineSpacing;

        var columns = (int)Math.Floor(
            (availableWidth + horizontalGap) /
            (buttonWidth + horizontalGap));

        columns = Math.Clamp(columns, 0, buttonCount);

        var showAllDice = false;

        if (columns > 0)
        {
            var rows = (buttonCount + columns - 1) / columns;

            var requiredHeight =
                rows * buttonHeight +
                (rows - 1) * verticalGap;

            // Give the centered WrapPanel exactly enough width
            // for the calculated number of columns.
            FullDice.Width =
                columns * buttonWidth +
                (columns - 1) * horizontalGap;

            showAllDice = requiredHeight <= availableHeight;
        }

        FullDice.IsVisible = showAllDice;
        CompactDie.IsVisible = !showAllDice;
    }
}