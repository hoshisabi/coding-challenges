using AoC.Shared;

namespace AoC.Year2026;

public class Day03 : IDay
{
    public int Year => 2026;
    public int Day => 3;

    public string SolvePart1(string[] input)
    {
        var maxX = input[0].Length;
        var maxY = input.Length;
        var boxes = 0;


        for (var y = 0; y < maxY; y++)
        {
            for (var x = 0; x < maxX; x++)
            {
                if (input[y][x] != '#') continue;
                for (var xp = x + 1; xp < maxX; xp++)
                {
                    if (input[y][xp] != '#') continue;
                    var yp = y + (xp - x);
                    if (yp >= maxY || xp >= maxX)
                    {
                        break;
                    }
                    if (input[yp][x] == '#' && input[yp][xp] == '#')
                    {
                        boxes++;
                    }
                }
            }
        }

        return boxes.ToString();
    }

    public string SolvePart2(string[] input)
    {
        var maxX = input[0].Length;
        var maxY = input.Length;
        var boxes = 0;


        for (var y = 0; y < maxY; y++)
        {
            for (var x = 0; x < maxX; x++)
            {
                if (input[y][x] != '#') continue;
                for (var xp = x + 1; xp < maxX; xp++)
                {
                    for (var yp = y; yp < maxY; yp++)
                    {
                        if (input[yp][xp] != '#') continue;

                        // We found two corners, x,y and xp,yp 
                        // Verify the other two corners
                        var deltax = xp - x;
                        var deltay = yp - y;
                        
                        // ok we have topmost, and right most
                        // now we walk left and down a similar amount
                        var xpp = xp - deltay;
                        var ypp = yp + deltax;
                        if (xpp < 0 || ypp >= maxY ||  input[ypp][xpp] != '#') continue;
                        
                        // now we walk left and up a similar amount
                        var xppp = xpp - deltax;
                        var yppp = ypp - deltay;
                        if (xppp < 0 || yppp < 0 || input[yppp][xppp] != '#') continue;

                        // If we found the fourth corner, we have a tree
                        // Console.WriteLine($"{x},{y}; {xp},{yp}; {xpp},{ypp}; {xppp},{yppp}");
                        boxes++;
                    }
                    
                }
            }
        }

        return boxes.ToString();
    }
}
