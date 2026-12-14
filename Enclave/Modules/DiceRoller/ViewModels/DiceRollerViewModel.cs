using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enclave.ViewModels;

namespace Enclave.Modules.DiceRoller.ViewModels;

public partial class DiceRollerViewModel : ViewModelBase
{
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
    public double BottomBarOpacity => HasSelection ? 1 : 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasRollResult))]
    private long? _lastRollTotal;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LastRollToolTip))]
    private string _lastRollFormula = string.Empty;

    public bool HasRollResult => LastRollTotal.HasValue;
    public string LastRollToolTip => $"Last roll: {LastRollFormula}";

    public string SelectedFormula =>
    string.Join(" + ",
        Dice
            .Where(die => die.Count > 0)
            .Select(die => $"{die.Count}d{die.Sides}"));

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

    private void OnDiePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DieSelectionViewModel.Count))
        {
            OnPropertyChanged(nameof(HasSelection));
            OnPropertyChanged(nameof(BottomBarOpacity));
            OnPropertyChanged(nameof(SelectedFormula));
        }
    }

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
        LastRollTotal = null;
        LastRollFormula = string.Empty;
    }

    [RelayCommand]
    private void Roll()
    {
        if (!HasSelection)
        {
            return;
        }        
        LastRollFormula = SelectedFormula;
        LastRollTotal = RollSelectionTotal();
    }

    private long RollSelectionTotal()
    {
        long total = 0;
        foreach (var die in Dice)
        {
            for (int i = 0; i < die.Count; i++)
            {
                total += Random.Shared.Next(1, die.Sides + 1);
            }
        }
        return total;
    }

    [RelayCommand]
    private void Advantage()
    {
        if (!HasSelection)
        {
            return;
        }

        LastRollFormula = SelectedFormula;
        LastRollTotal = Math.Max(RollSelectionTotal(), RollSelectionTotal());
    }

    [RelayCommand]
    private void Disadvantage()
    {
        if (!HasSelection)
        {
            return;
        }

        LastRollFormula = SelectedFormula;
        LastRollTotal = Math.Min(RollSelectionTotal(), RollSelectionTotal());
    }
}
