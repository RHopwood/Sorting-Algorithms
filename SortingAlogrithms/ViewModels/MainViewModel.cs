using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SortingAlogrithms.Sorting;

namespace SortingAlogrithms.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const int MaximumInputCount = 30;
    private readonly Random _random = new();
    private IReadOnlyList<SortStep> _steps = Array.Empty<SortStep>();
    private SortingAlgorithmOption? _runAlgorithm;

    public MainViewModel()
    {
        Algorithms =
        [
            new("Bubble sort", SortingAlgorithm.Bubble),
            new("Selection sort", SortingAlgorithm.Selection),
            new("Insertion sort", SortingAlgorithm.Insertion),
            new("Merge sort", SortingAlgorithm.Merge),
            new("Quick sort", SortingAlgorithm.Quick),
        ];
        SelectedAlgorithm = Algorithms[0];
    }

    public ObservableCollection<SortingAlgorithmOption> Algorithms { get; }
    public ObservableCollection<SortBar> Bars { get; } = [];

    [ObservableProperty]
    public partial string InputValues { get; set; } = "8, 3, 5, 1, 9, 2";

    [ObservableProperty]
    public partial SortingAlgorithmOption SelectedAlgorithm { get; set; } =
        new("Bubble sort", SortingAlgorithm.Bubble);

    [ObservableProperty]
    public partial int CurrentStepIndex { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "Choose an algorithm and run it to explore each step.";

    public string StepDescription =>
        _steps.Count == 0 ? "Your sorting steps will appear here." : _steps[CurrentStepIndex].Description;

    public string ProgressText =>
        _steps.Count == 0 ? "No sort run yet" : $"Step {CurrentStepIndex + 1} of {_steps.Count}";

    public string MetricsText
    {
        get
        {
            if (_steps.Count == 0)
                return "Comparisons: 0  |  Writes: 0";

            var step = _steps[CurrentStepIndex];
            return $"Comparisons: {step.Comparisons}  |  Writes: {step.Writes}";
        }
    }

    public string AlgorithmDetails => _runAlgorithm is null
        ? "Run an algorithm to see its time complexity and stability."
        : $"Last run: {_runAlgorithm.Name}  |  {_runAlgorithm.Details}";

    public bool CanGoToPreviousStep => CurrentStepIndex > 0;
    public bool CanGoToNextStep => _steps.Count > 0 && CurrentStepIndex < _steps.Count - 1;

    [RelayCommand]
    private void RunSort()
    {
        var tokens = InputValues.Split([',', ' ', ';', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0 || tokens.Length > MaximumInputCount ||
            tokens.Any(token => !int.TryParse(token, out _)))
        {
            StatusMessage = $"Enter between 1 and {MaximumInputCount} whole numbers, separated by commas or spaces.";
            return;
        }

        var values = tokens.Select(int.Parse).ToArray();
        _steps = SortingService.CreateSteps(values, SelectedAlgorithm.Algorithm);
        _runAlgorithm = SelectedAlgorithm;
        CurrentStepIndex = 0;
        RefreshStep();
        StatusMessage = $"{SelectedAlgorithm.Name} is ready. Use Previous and Next to inspect each operation.";
    }

    [RelayCommand]
    private void GenerateRandom()
    {
        var values = Enumerable.Range(0, 10)
            .Select(_ => _random.Next(1, 100))
            .ToArray();
        InputValues = string.Join(", ", values);
        RunSort();
    }

    [RelayCommand(CanExecute = nameof(CanGoToPreviousStep))]
    private void PreviousStep()
    {
        if (CanGoToPreviousStep)
            CurrentStepIndex--;
    }

    [RelayCommand(CanExecute = nameof(CanGoToNextStep))]
    private void NextStep()
    {
        if (CanGoToNextStep)
            CurrentStepIndex++;
    }

    partial void OnCurrentStepIndexChanged(int value)
    {
        RefreshStep();
    }

    private void RefreshStep()
    {
        if (_steps.Count > 0)
        {
            var step = _steps[CurrentStepIndex];
            var minimum = step.Values.Min();
            var maximum = step.Values.Max();
            var range = Math.Max(1L, (long)maximum - minimum);

            Bars.Clear();
            for (var index = 0; index < step.Values.Count; index++)
            {
                var highlighted = index == step.FirstIndex || index == step.SecondIndex || index == step.PivotIndex;
                var height = 24 + (int)(((long)step.Values[index] - minimum) * 156 / range);
                Bars.Add(new SortBar(step.Values[index], height, highlighted));
            }
        }

        OnPropertyChanged(nameof(StepDescription));
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(MetricsText));
        OnPropertyChanged(nameof(AlgorithmDetails));
        OnPropertyChanged(nameof(CanGoToPreviousStep));
        OnPropertyChanged(nameof(CanGoToNextStep));
        PreviousStepCommand.NotifyCanExecuteChanged();
        NextStepCommand.NotifyCanExecuteChanged();
    }
}

public sealed record SortingAlgorithmOption(string Name, SortingAlgorithm Algorithm)
{
    public string Details => Algorithm switch
    {
        SortingAlgorithm.Bubble => "Time: O(n²) average/worst  |  Stable",
        SortingAlgorithm.Selection => "Time: O(n²) average/worst  |  Not stable",
        SortingAlgorithm.Insertion => "Time: O(n²) average/worst, O(n) best  |  Stable",
        SortingAlgorithm.Merge => "Time: O(n log n)  |  Stable",
        SortingAlgorithm.Quick => "Time: O(n log n) average, O(n²) worst  |  Not stable",
        _ => throw new ArgumentOutOfRangeException(nameof(Algorithm)),
    };
}

public sealed record SortBar(int Value, int Height, bool IsHighlighted)
{
    public Avalonia.Media.IBrush BarBrush =>
        IsHighlighted ? Avalonia.Media.Brushes.Orange : Avalonia.Media.Brushes.CornflowerBlue;
}
