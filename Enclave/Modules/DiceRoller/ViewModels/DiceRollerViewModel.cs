using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enclave.ViewModels;
using Enclave.Modules.DiceRoller.Models;
using Enclave.Modules.DiceRoller.Services;

namespace Enclave.Modules.DiceRoller.ViewModels;

public partial class DiceRollerViewModel : ViewModelBase
{
    // Observable state
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Modifier))]
    [NotifyPropertyChangedFor(nameof(IsModifierValid))]
    [NotifyPropertyChangedFor(nameof(ModifierErrors))]
    [NotifyCanExecuteChangedFor(nameof(RollCommand))]
    [NotifyCanExecuteChangedFor(nameof(AdvantageCommand))]
    [NotifyCanExecuteChangedFor(nameof(DisadvantageCommand))]
    private string? _modifierText = "0";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasRollResult))]
    [NotifyPropertyChangedFor(nameof(LastRollToolTip))]
    [NotifyPropertyChangedFor(nameof(BottomBarOpacity))]
    private long? _lastRollTotal;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LastRollToolTip))]
    private string _lastRollFormula = string.Empty;

    private readonly RollingService _rollingService = new();

    // Public state and derived values
    // These are the seven fixed choices in the standard dice toolbar.
    public IReadOnlyList<DieSelectionViewModel> Dice { get; } =
        new List<DieSelectionViewModel>
        {
            new(4, "four"),
            new(6, "six"),
            new(8, "eight"),
            new(10, "ten"),
            new(12, "twelve"),
            new(20, "twenty"),
            new(100, "hundred"),
        }.AsReadOnly();

    public bool HasSelection => Dice.Any(die => die.IsSelected);

    public string SelectedFormula =>
    string.Join(" + ",
        Dice
            .Where(die => die.Count > 0)
            .Select(die => $"{die.Count}d{die.Sides}"));

    public double TopBarOpacity => HasSelection ? 1 : 0;
    public double BottomBarOpacity => HasRollResult ? 1 : 0;

    public int? Modifier
    {
        get
        {
            if (string.IsNullOrWhiteSpace(ModifierText))
                return 0;

            return int.TryParse(ModifierText, out var value)
                ? value
                : null;
        }
    }

    public bool IsModifierValid => Modifier.HasValue;

    public object[]? ModifierErrors => IsModifierValid
        ? null
        : new object[] { "Enter a whole number, such as 3 or -2." };

    public bool HasRollResult => LastRollTotal.HasValue;

    public string LastRollToolTip => $"Last roll: {LastRollFormula} = {LastRollTotal}";

    // Roll prerequisites and formula
    private bool CanRoll => HasSelection && IsModifierValid;

    private string FormulaForRoll =>
        Modifier is int modifier && modifier != 0
            ? $"{SelectedFormula} {modifier:+0;-0}"
            : SelectedFormula;

    public DiceRollerViewModel()
    {
        foreach (var die in Dice)
        {
            die.PropertyChanged += OnDiePropertyChanged;
        }
        if (Avalonia.Controls.Design.IsDesignMode)
        {
            Dice[0].Count = 2;
            Dice[5].Count = 1;
        }
    }

    // Selection commands
    [RelayCommand]
    private void AddDie(DieSelectionViewModel die)
    {
        die.Count++;
    }

    [RelayCommand]
    private void RemoveDie(DieSelectionViewModel die)
    {
        if (die.Count > 0)
        {
            die.Count--;
        }
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var die in Dice)
        {
            die.Count = 0;
        }
        ModifierText = "0";
    }

    // Roll commands
    [RelayCommand(CanExecute = nameof(CanRoll))]
    private void Roll()
    {
        ExecuteRoll(RollMode.Normal);
    }

    [RelayCommand(CanExecute = nameof(CanRoll))]
    private void Advantage()
    {
        ExecuteRoll(RollMode.Advantage);
    }

    [RelayCommand(CanExecute = nameof(CanRoll))]
    private void Disadvantage()
    {
        ExecuteRoll(RollMode.Disadvantage);
    }

    private void ExecuteRoll(RollMode mode)
    {
        if (!CanRoll)
        {
            return;
        }

        var entry = _rollingService.Roll(FormulaForRoll, mode);

        LastRollFormula = entry.Formula;
        LastRollTotal = entry.FinalTotal;
    }

    private void OnDiePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DieSelectionViewModel.Count))
        {
            OnPropertyChanged(nameof(HasSelection));
            OnPropertyChanged(nameof(TopBarOpacity));
            OnPropertyChanged(nameof(SelectedFormula));

            RollCommand.NotifyCanExecuteChanged();
            AdvantageCommand.NotifyCanExecuteChanged();
            DisadvantageCommand.NotifyCanExecuteChanged();
        }
    }
}
