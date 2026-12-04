using AoC.Shared;

namespace AoC.Year2026;

public class Day01 : IDay
{
    public int Year => 2026;
    public int Day => 1;

    public string SolvePart1(string[] input)
    {
        var top1 = -1;
        var top2 = -2;
        var top3 = -3;

        var counts = new int[1000];
        foreach (var line in input)
        {
            var x = int.Parse(line);
            var count = ++counts[x];
            var countTop1 = top1 >= 0 ? counts[top1] : -1;
            var countTop2 = top2 >= 0 ? counts[top2] : -1;
            var countTop3 = top3 >= 0 ? counts[top3] : -1;

            if (x != top1 && x != top2 && x != top3 && count > countTop3)
            {
                top3 = x;
                countTop3 = count;
            }

            if (countTop3 > countTop2)
            {
                (top3, top2) = (top2, top3);
                (countTop3, countTop2) = (countTop2, countTop3);
            }

            if (countTop2 > countTop1)
            {
                (top1, top2) = (top2, top1);
            }
        }

        return ((long)top1 * top2 * top3).ToString();
    }

    public string SolvePart2(string[] input)
    {
        // First pass: count frequencies
        var counts = new int[1000];
        foreach (var line in input)
        {
            counts[int.Parse(line)]++;
        }

        int bottom1 = -1, bottom2 = -1, bottom3 = -1;
        int bottom1Count = int.MaxValue, bottom2Count = int.MaxValue, bottom3Count = int.MaxValue;

        // Second pass: pick the 3 least-common values that appeared at least once
        for (var x = 0; x < counts.Length; x++)
        {
            var count = counts[x];
            if (count == 0) continue;

            if (count < bottom3Count)
            {
                bottom3Count = count;
                bottom3 = x;
            }

            if (bottom3Count < bottom2Count)
            {
                (bottom3, bottom3Count, bottom2, bottom2Count) = (bottom2, bottom2Count, bottom3, bottom3Count);
            }

            if (bottom2Count < bottom1Count)
            {
                (bottom2, bottom2Count, bottom1, bottom1Count) = (bottom1, bottom1Count, bottom2, bottom2Count);
            }
        }

        return ((long)bottom1 * bottom2 * bottom3).ToString();
    }
}
