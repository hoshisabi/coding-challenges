using AoC.Shared;

namespace AoC.Year2026;

public class Day02: IDay
{
    private const string sequence = "roygbv";
    private const string sortOrder = "rvbgyo";
    public int Year => 2026;
    public int Day => 2;

    private static int DistanceOneMove(char start, char move)
    {
        var index = sequence.IndexOf(move);
        var state = sequence.IndexOf(start);
        var distance = -1;
        // ReSharper disable once InvertIf
        if (index != -1)
        {
            if (index <= state)
            {
                index += sequence.Length;
            }

            distance = index - state;
        }

        return distance;
    }

    private static int DistanceInstructions(string instructions)
    {
        var state = 'r';
        var total = 0;
        foreach (var move in instructions)
        {
            var distance = 0;
            distance = DistanceOneMove(state, move);
            total += distance;
            state = move;
        }

        return total;
    }
    
    private static string EvilSort(string instructions)
    {
        return string.Concat(instructions.OrderBy(c => sortOrder.IndexOf(c)));
    }
    
    public string SolvePart1(string[] input)
    {
        return DistanceInstructions(input[0]).ToString();   
    }

    public string SolvePart2(string[] input)
    {
        return DistanceInstructions(EvilSort(input[0])).ToString();
    }
}
