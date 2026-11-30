using SortingAlogrithms.Sorting;
using Xunit;

namespace SortingAlogrithms.Tests;

public class SortingServiceTests
{
    public static IEnumerable<object[]> Algorithms =>
        Enum.GetValues<SortingAlgorithm>().Select(algorithm => new object[] { algorithm });

    [Theory]
    [MemberData(nameof(Algorithms))]
    public void SortsValuesWithoutChangingInput(SortingAlgorithm algorithm)
    {
        var input = new[] { 5, -2, 5, 0, int.MaxValue, int.MinValue, 3 };
        var original = (int[])input.Clone();

        var steps = SortingService.CreateSteps(input, algorithm);

        Assert.Equal(original, input);
        Assert.Equal(original, steps[0].Values);
        Assert.Equal(new[] { int.MinValue, -2, 0, 3, 5, 5, int.MaxValue }, steps[^1].Values);
        Assert.Equal("Sorting complete", steps[^1].Description);
    }

    [Theory]
    [MemberData(nameof(Algorithms))]
    public void HandlesEmptySingletonSortedAndReversedInputs(SortingAlgorithm algorithm)
    {
        int[][] cases =
        [
            [],
            [42],
            [-3, -1, 0, 8],
            [9, 6, 3, 0, -3],
        ];

        foreach (var input in cases)
        {
            var steps = SortingService.CreateSteps(input, algorithm);

            Assert.Equal(input.Order(), steps[^1].Values);
            Assert.Equal(input, steps[0].Values);
        }
    }

    [Theory]
    [MemberData(nameof(Algorithms))]
    public void RecordsNondecreasingOperationCounts(SortingAlgorithm algorithm)
    {
        var steps = SortingService.CreateSteps([4, 1, 3, 2], algorithm);

        Assert.All(steps, step =>
        {
            Assert.True(step.Comparisons >= 0);
            Assert.True(step.Writes >= 0);
        });
        Assert.Equal(steps.OrderBy(step => step.Comparisons).Select(step => step.Comparisons), steps.Select(step => step.Comparisons));
        Assert.Equal(steps.OrderBy(step => step.Writes).Select(step => step.Writes), steps.Select(step => step.Writes));
    }

    [Theory]
    [MemberData(nameof(Algorithms))]
    public void SortsDeterministicRandomInputs(SortingAlgorithm algorithm)
    {
        var random = new Random(731);

        for (var trial = 0; trial < 80; trial++)
        {
            var input = Enumerable.Range(0, random.Next(0, 31))
                .Select(_ => random.Next(-100, 101))
                .ToArray();

            var steps = SortingService.CreateSteps(input, algorithm);

            Assert.Equal(input.Order(), steps[^1].Values);
            Assert.Equal(input, steps[0].Values);
        }
    }
}
