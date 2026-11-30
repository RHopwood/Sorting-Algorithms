using System;
using System.Collections.Generic;

namespace SortingAlogrithms.Sorting;

public static class SortingService
{
    public static IReadOnlyList<SortStep> CreateSteps(int[] values, SortingAlgorithm algorithm)
    {
        ArgumentNullException.ThrowIfNull(values);
        var working = (int[])values.Clone();
        var steps = new List<SortStep>();
        var comparisons = 0;
        var writes = 0;

        AddStep("Starting order", null, null, null);
        switch (algorithm)
        {
            case SortingAlgorithm.Bubble:
                BubbleSort();
                break;
            case SortingAlgorithm.Selection:
                SelectionSort();
                break;
            case SortingAlgorithm.Insertion:
                InsertionSort();
                break;
            case SortingAlgorithm.Merge:
                MergeSort(0, working.Length - 1);
                break;
            case SortingAlgorithm.Quick:
                QuickSort(0, working.Length - 1);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unknown sorting algorithm.");
        }

        AddStep("Sorting complete", null, null, null);
        return steps;

        void AddStep(string description, int? firstIndex, int? secondIndex, int? pivotIndex) =>
            steps.Add(new SortStep((int[])working.Clone(), description, firstIndex, secondIndex, pivotIndex, comparisons, writes));

        void Swap(int first, int second)
        {
            (working[first], working[second]) = (working[second], working[first]);
            writes += 2;
        }

        void BubbleSort()
        {
            for (var end = working.Length - 1; end > 0; end--)
            {
                var swapped = false;
                for (var index = 0; index < end; index++)
                {
                    comparisons++;
                    AddStep($"Compare {working[index]} and {working[index + 1]}.", index, index + 1, null);
                    if (working[index] <= working[index + 1])
                        continue;

                    Swap(index, index + 1);
                    swapped = true;
                    AddStep($"Swap them: {working[index]} and {working[index + 1]}.", index, index + 1, null);
                }

                if (!swapped)
                    break;
            }
        }

        void SelectionSort()
        {
            for (var start = 0; start < working.Length - 1; start++)
            {
                var minimum = start;
                for (var index = start + 1; index < working.Length; index++)
                {
                    comparisons++;
                    AddStep($"Compare {working[index]} with the current minimum {working[minimum]}.", minimum, index, null);
                    if (working[index] < working[minimum])
                        minimum = index;
                }

                if (minimum == start)
                    continue;

                Swap(start, minimum);
                AddStep($"Move the minimum value {working[start]} into position {start}.", start, minimum, null);
            }
        }

        void InsertionSort()
        {
            for (var index = 1; index < working.Length; index++)
            {
                var value = working[index];
                var position = index - 1;
                while (position >= 0)
                {
                    comparisons++;
                    AddStep($"Compare {working[position]} with the value {value} being inserted.", position, index, null);
                    if (working[position] <= value)
                        break;

                    working[position + 1] = working[position];
                    writes++;
                    AddStep($"Shift {working[position]} one place to the right.", position, position + 1, null);
                    position--;
                }

                working[position + 1] = value;
                writes++;
                AddStep($"Insert {value} into position {position + 1}.", position + 1, index, null);
            }
        }

        void MergeSort(int low, int high)
        {
            if (low >= high)
                return;

            var middle = low + (high - low) / 2;
            MergeSort(low, middle);
            MergeSort(middle + 1, high);
            Merge(low, middle, high);
        }

        void Merge(int low, int middle, int high)
        {
            var left = working[low..(middle + 1)];
            var right = working[(middle + 1)..(high + 1)];
            var leftIndex = 0;
            var rightIndex = 0;
            var target = low;

            while (leftIndex < left.Length && rightIndex < right.Length)
            {
                comparisons++;
                AddStep($"Compare {left[leftIndex]} and {right[rightIndex]} before merging.", low + leftIndex, middle + 1 + rightIndex, null);
                working[target] = left[leftIndex] <= right[rightIndex] ? left[leftIndex++] : right[rightIndex++];
                writes++;
                AddStep($"Write {working[target]} into position {target}.", target, null, null);
                target++;
            }

            while (leftIndex < left.Length)
            {
                working[target] = left[leftIndex++];
                writes++;
                AddStep($"Write {working[target]} into position {target}.", target, null, null);
                target++;
            }

            while (rightIndex < right.Length)
            {
                working[target] = right[rightIndex++];
                writes++;
                AddStep($"Write {working[target]} into position {target}.", target, null, null);
                target++;
            }
        }

        void QuickSort(int low, int high)
        {
            if (low >= high)
                return;

            var pivot = Partition(low, high);
            QuickSort(low, pivot - 1);
            QuickSort(pivot + 1, high);
        }

        int Partition(int low, int high)
        {
            var pivotValue = working[high];
            AddStep($"Choose {pivotValue} as the pivot.", high, null, high);
            var smallerEnd = low;
            for (var index = low; index < high; index++)
            {
                comparisons++;
                AddStep($"Compare {working[index]} with pivot {pivotValue}.", index, high, high);
                if (working[index] > pivotValue)
                    continue;

                if (smallerEnd != index)
                {
                    Swap(smallerEnd, index);
                    AddStep($"Move {working[smallerEnd]} to the pivot's left side.", smallerEnd, index, high);
                }

                smallerEnd++;
            }

            if (smallerEnd != high)
            {
                Swap(smallerEnd, high);
                AddStep($"Place pivot {working[smallerEnd]} in its final position.", smallerEnd, high, smallerEnd);
            }

            return smallerEnd;
        }
    }
}
