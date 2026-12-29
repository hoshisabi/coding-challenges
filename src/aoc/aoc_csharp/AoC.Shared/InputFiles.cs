using System.Net;
using System.Text.RegularExpressions;

namespace AoC.Shared;

/// <summary>
/// Input file layout under the data root:
/// <code>
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03.txt              real input (downloaded)
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03-p1.expected       optional: part 1 answer for the real input (-p2 for part 2)
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03-test-p1.txt       example input for part 1 only (-p2 for part 2)
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03-test-p1.expected  optional: the whole file is the part 1 answer
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03-test2-p1.txt      more examples: test2, test3, ...
///   &lt;root&gt;/&lt;year&gt;/aoc2026-03-test.txt          no -p1/-p2: example input shared by both parts
/// </code>
/// </summary>
public static class InputFiles
{
    private static readonly HttpClient Http = CreateClient();

    public static string YearDir(int year) => Path.Combine(EnvProvider.GetBaseDataPath(), year.ToString());

    public static string RealPath(int year, int day) => Path.Combine(YearDir(year), $"aoc{year}-{day:D2}.txt");

    public static string TestPath(int year, int day, int part) =>
        Path.Combine(YearDir(year), $"aoc{year}-{day:D2}-test-p{part}.txt");

    /// <summary>
    /// Example inputs and the parts each one runs. A shared input skips any part that has
    /// its own non-empty file: test-p2.txt replaces test.txt for part 2.
    /// </summary>
    public static IReadOnlyList<(string Path, int[] Parts)> Tests(int year, int day)
    {
        var dir = YearDir(year);
        if (!Directory.Exists(dir)) return [];

        var tests = new List<(string, int[])>();
        foreach (var path in Directory.GetFiles(dir, $"aoc{year}-{day:D2}-test*.txt").Order(StringComparer.Ordinal))
        {
            var suffix = Regex.Match(path, @"-p([12])\.txt$");
            int[] parts = suffix.Success
                ? [int.Parse(suffix.Groups[1].Value)]
                : new[] { 1, 2 }.Where(p => !HasContent(WithPart(path, p, ".txt"))).ToArray();
            if (parts.Length > 0) tests.Add((path, parts));
        }
        return tests;

        static bool HasContent(string path) => new FileInfo(path) is { Exists: true, Length: > 0 };
    }

    /// <summary>aoc2026-03-test.txt and aoc2026-03-test-p1.txt both give aoc2026-03-test-p1.expected.</summary>
    public static string ExpectedPath(string inputPath, int part) => WithPart(inputPath, part, ".expected");

    private static string WithPart(string inputPath, int part, string extension) =>
        Regex.Replace(inputPath, @"(-p[12])?\.txt$", $"-p{part}{extension}");

    /// <summary>
    /// Expected answer for one part, or null when there is no .expected file or it holds only "?" or
    /// whitespace. The answer may span several lines.
    /// </summary>
    public static string? ReadExpected(string inputPath, int part)
    {
        var path = ExpectedPath(inputPath, part);
        if (!File.Exists(path)) return null;
        var text = NormalizeAnswer(File.ReadAllText(path));
        return text.Trim() is "" or "?" ? null : text;
    }

    /// <summary>Ignores line-ending style, trailing spaces, and blank lines at either end.</summary>
    public static string NormalizeAnswer(string answer) =>
        string.Join('\n', answer.ReplaceLineEndings("\n").Split('\n').Select(line => line.TrimEnd())).Trim('\n');

    /// <summary>Puzzles unlock at midnight US Eastern (UTC-5 in December).</summary>
    public static DateTimeOffset UnlockTime(int year, int day) => new(year, 12, day, 0, 0, 0, TimeSpan.FromHours(-5));

    /// <summary>
    /// Downloads the real input if it isn't already on disk. Needs AOC_SESSION (environment or .env).
    /// Returns false with a reason instead of throwing, so the runner can keep going.
    /// </summary>
    public static bool TryDownload(int year, int day, out string message)
    {
        var path = RealPath(year, day);
        if (File.Exists(path))
        {
            message = $"already have {path}";
            return true;
        }

        if (DateTimeOffset.UtcNow < UnlockTime(year, day))
        {
            message = $"{year} day {day} unlocks at {UnlockTime(year, day).ToLocalTime():yyyy-MM-dd HH:mm} local time";
            return false;
        }

        var session = EnvProvider.Get("AOC_SESSION");
        if (session == null)
        {
            message = "AOC_SESSION is not set (environment or .env); can't download input";
            return false;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, $"https://adventofcode.com/{year}/day/{day}/input");
        request.Headers.Add("Cookie", $"session={session}");
        using var response = Http.Send(request);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            message = $"download failed: HTTP {(int)response.StatusCode} {response.ReasonPhrase}" +
                      (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.InternalServerError
                          ? " (AOC_SESSION may have expired)"
                          : "");
            return false;
        }

        var text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        Directory.CreateDirectory(YearDir(year));
        File.WriteAllText(path, text.Replace("\r\n", "\n").TrimEnd('\n') + "\n");
        message = $"downloaded {path}";
        return true;
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        // AoC asks automated tools to identify themselves.
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "hoshisabi-coding-challenges/1.0 (+https://github.com/hoshisabi/coding-challenges)");
        return client;
    }
}
