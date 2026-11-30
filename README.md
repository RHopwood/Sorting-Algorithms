# Sorting Algorithms

Last updated: 2026-11-30

An Avalonia MVVM app for exploring how sorting algorithms work. Enter up to 30 whole numbers, choose an algorithm, and step through the comparisons and array writes. The highlighted bars show the values involved in each step.

## Run

Open `SortingAlogrithms.slnx` in Rider, or run the app from the repository root:

```sh
dotnet run --project SortingAlogrithms/SortingAlogrithms.csproj
```

Run the sorting tests with:

```sh
dotnet test SortingAlogrithms.slnx
```

## Algorithms

| Algorithm | Time complexity | Stable |
|---|---|---|
| Bubble sort | O(n²) average/worst | Yes |
| Selection sort | O(n²) | No |
| Insertion sort | O(n²) average/worst, O(n) best | Yes |
| Merge sort | O(n log n) | Yes |
| Quick sort | O(n log n) average, O(n²) worst | No |

The algorithm implementations are in `SortingAlogrithms/Sorting/SortingService.cs`; each step stores a snapshot and cumulative comparison/write counts, so the sorting logic can be tested independently of Avalonia.

## Practice ideas

- Set a breakpoint in a sorting method and use Rider's debugger to inspect the array, loop indexes, and step history.
- Try an already-sorted list, reversed list, duplicates, negative numbers, and a single value; predict how the algorithms will differ.
- Ask Copilot to explain one small method or propose an edge-case test. Review the explanation or generated code, then run the test suite.
