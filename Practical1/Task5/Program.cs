using System;

namespace Task5
{
public class Program
{
    public static double GetAverage(int[] marks)
    {
        if (marks.Length == 0) return 0;
        int sum = 0;
        foreach (int mark in marks)
            sum += mark;
        return (double)sum / marks.Length;
    }
    public static int GetMin(int[] marks)
    {
        int min = marks[0];
        foreach (int mark in marks)
            if (mark < min) min = mark;
        return min;
    }
    public static int GetMax(int[] marks)
    {
        int max = marks[0];
        foreach (int mark in marks)
            if (mark > max) max = mark;
        return max;
    }
    public static void PrintGroupStatistics(int[][] groups)
    {
        for (int i = 0; i < groups.Length; i++)
        {
            double avg = GetAverage(groups[i]);
            int min = GetMin(groups[i]);
            int max = GetMax(groups[i]);

            Console.WriteLine($"Група {i + 1}: Середній = {avg:F2}, Мінімальний = {min}, Максимальний = {max}");
        }
    }
    static void Main()
    {
        int[][] groups = new int[][]
        {
            new int[] { 60, 70, 75, 85, 90, 100 },
            new int[] { 75, 65, 95, 85, 75, 100 },
            new int[] { 86, 100, 76, 97, 68}
        };

        PrintGroupStatistics(groups);
    }
}
}