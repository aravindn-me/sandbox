using System;
using System.Collections.Generic;
using System.Linq;

public class ArrayDuplicates
{
    /// <summary>
    /// Finds all duplicate elements in an array.
    /// </summary>
    public static List<int> FindDuplicates(int[] nums)
    {
        var duplicates = new HashSet<int>();
        var seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (!seen.Add(num))
            {
                duplicates.Add(num);
            }
        }

        return duplicates.ToList();
    }

    /// <summary>
    /// Finds the first duplicate element in an array.
    /// Returns -1 if no duplicate is found.
    /// </summary>
    public static int FindFirstDuplicate(int[] nums)
    {
        var seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (!seen.Add(num))
            {
                return num;
            }
        }

        return -1;
    }

    /// <summary>
    /// Counts occurrences of each element.
    /// </summary>
    public static Dictionary<int, int> CountDuplicates(int[] nums)
    {
        return nums
            .GroupBy(x => x)
            .Where(g => g.Count() > 1)
            .ToDictionary(g => g.Key, g => g.Count());
    }

   /* static void Main()
    {
        int[] nums = { 1, 2, 3, 2, 4, 5, 3, 6 };

        Console.WriteLine("Array: " + string.Join(", ", nums));
        Console.WriteLine("\nAll Duplicates: " + string.Join(", ", FindDuplicates(nums)));
        Console.WriteLine("First Duplicate: " + FindFirstDuplicate(nums));

        var counts = CountDuplicates(nums);
        Console.WriteLine("\nDuplicate Counts:");
        foreach (var kvp in counts)
        {
            Console.WriteLine($"  {kvp.Key} appears {kvp.Value} times");
        }
    }*/
}
