// Days are discovered automatically. Run `dotnet run -- --help` for options.
return AoC.Shared.AocRunner.Run(args);

/*
 * For now:
 * Usage: dotnet run -- [days] [options]
 *
   days            Day numbers or ranges: 3   1 4 7   1-5   all
                   (default: the highest-numbered day in the project)

  -t, --test      Run only the example inputs (aoc<year>-<dd>-test*.txt)
  -r, --real      Run only the real input
                  (default: examples first, then real)
  --fetch         Download real inputs for the chosen days, then exit
  --no-warmup     Skip the untimed JIT warm-up run before real-input timing
  --print-data-path  Print the resolved input directory and exit
  -h, --help      Show this help

Missing real input is downloaded automatically when AOC_SESSION is set.
Example inputs ending in -p1.txt or -p2.txt run that part only. Answers are
checked against <input>-p1.expected and <input>-p2.expected; the exit code
is 1 when a check fails or a part throws.
 */
