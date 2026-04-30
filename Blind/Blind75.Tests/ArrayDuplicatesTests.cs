using Xunit;
using System.Collections.Generic;

public class ArrayDuplicatesTests
{
    // --- FindDuplicates ---

    [Fact]
    public void FindDuplicates_MultipleDuplicates_ReturnsAllDuplicates()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { 1, 2, 3, 2, 4, 5, 3, 6 });
        Assert.Equal(new HashSet<int> { 2, 3 }, new HashSet<int>(result));
    }

    [Fact]
    public void FindDuplicates_NoDuplicates_ReturnsEmpty()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { 1, 2, 3, 4 });
        Assert.Empty(result);
    }

    [Fact]
    public void FindDuplicates_EmptyArray_ReturnsEmpty()
    {
        var result = ArrayDuplicates.FindDuplicates(System.Array.Empty<int>());
        Assert.Empty(result);
    }

    [Fact]
    public void FindDuplicates_SingleElement_ReturnsEmpty()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { 7 });
        Assert.Empty(result);
    }

    [Fact]
    public void FindDuplicates_AllSameElement_ReturnsThatElement()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { 5, 5, 5, 5 });
        Assert.Equal(new List<int> { 5 }, result);
    }

    [Fact]
    public void FindDuplicates_NegativeNumbers_DetectsDuplicates()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { -1, -2, -1, 3 });
        Assert.Equal(new List<int> { -1 }, result);
    }

    [Fact]
    public void FindDuplicates_ElementAppearsMoreThanTwice_ReportedOnce()
    {
        var result = ArrayDuplicates.FindDuplicates(new[] { 1, 1, 1, 2 });
        Assert.Single(result);
        Assert.Contains(1, result);
    }

    // --- FindFirstDuplicate ---

    [Fact]
    public void FindFirstDuplicate_ReturnFirstSeenDuplicate()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(new[] { 1, 2, 3, 2, 4, 3 });
        Assert.Equal(2, result);
    }

    [Fact]
    public void FindFirstDuplicate_NoDuplicates_ReturnsMinusOne()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(new[] { 1, 2, 3, 4 });
        Assert.Equal(-1, result);
    }

    [Fact]
    public void FindFirstDuplicate_EmptyArray_ReturnsMinusOne()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(System.Array.Empty<int>());
        Assert.Equal(-1, result);
    }

    [Fact]
    public void FindFirstDuplicate_SingleElement_ReturnsMinusOne()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(new[] { 42 });
        Assert.Equal(-1, result);
    }

    [Fact]
    public void FindFirstDuplicate_DuplicateAtStart_ReturnsCorrectly()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(new[] { 3, 3, 1, 2 });
        Assert.Equal(3, result);
    }

    [Fact]
    public void FindFirstDuplicate_NegativeNumberDuplicated_ReturnsIt()
    {
        int result = ArrayDuplicates.FindFirstDuplicate(new[] { -5, 1, -5, 2 });
        Assert.Equal(-5, result);
    }

    // --- CountDuplicates ---

    [Fact]
    public void CountDuplicates_MultipleDuplicates_ReturnsCorrectCounts()
    {
        var result = ArrayDuplicates.CountDuplicates(new[] { 1, 2, 3, 2, 4, 5, 3, 3 });
        Assert.Equal(2, result[2]);
        Assert.Equal(3, result[3]);
        Assert.False(result.ContainsKey(1));
    }

    [Fact]
    public void CountDuplicates_NoDuplicates_ReturnsEmpty()
    {
        var result = ArrayDuplicates.CountDuplicates(new[] { 1, 2, 3 });
        Assert.Empty(result);
    }

    [Fact]
    public void CountDuplicates_EmptyArray_ReturnsEmpty()
    {
        var result = ArrayDuplicates.CountDuplicates(System.Array.Empty<int>());
        Assert.Empty(result);
    }

    [Fact]
    public void CountDuplicates_AllSame_ReturnsTotalCount()
    {
        var result = ArrayDuplicates.CountDuplicates(new[] { 4, 4, 4 });
        Assert.Single(result);
        Assert.Equal(3, result[4]);
    }

    [Fact]
    public void CountDuplicates_UniqueAndDuplicate_OnlyDuplicateInResult()
    {
        var result = ArrayDuplicates.CountDuplicates(new[] { 10, 20, 10 });
        Assert.Single(result);
        Assert.Equal(2, result[10]);
    }
}
