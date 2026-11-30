using System.Collections.Generic;

namespace SortingAlogrithms.Sorting;

public sealed record SortStep(
    IReadOnlyList<int> Values,
    string Description,
    int? FirstIndex,
    int? SecondIndex,
    int? PivotIndex,
    int Comparisons,
    int Writes);
