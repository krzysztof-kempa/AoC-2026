//--- Day 11: Sprawling Warehouse ---
//using System.Text.RegularExpressions;

//var instructions = File.ReadAllLines(@"..\..\..\Input.txt");

//// 1. acc = acc + n
//var add = new Regex(@"^acc = acc \+ (-?\d+)$");

//// 2. acc = acc + n if acc OP m
//var addIf = new Regex(@"^acc = acc \+ (-?\d+) if acc ([<>]) (-?\d+)$");

//// 3. acc = n - acc
//var sub = new Regex(@"^acc = (-?\d+) - acc$");

//// 4. acc = n - acc if acc OP m
//var subIf = new Regex(@"^acc = (-?\d+) - acc if acc ([<>]) (-?\d+)$");

//var acc = 2026L;

//foreach (var instruction in instructions)
//{
//    Match match;

//    if ((match = add.Match(instruction)).Success)
//    {
//        acc += long.Parse(match.Groups[1].Value);
//    }
//    else if ((match = addIf.Match(instruction)).Success)
//    {
//        if (Condition(match.Groups[2].Value, long.Parse(match.Groups[3].Value)))
//        {
//            acc += long.Parse(match.Groups[1].Value);
//        }
//    }
//    else if ((match = sub.Match(instruction)).Success)
//    {
//        acc = long.Parse(match.Groups[1].Value) - acc;
//    }
//    else if ((match = subIf.Match(instruction)).Success)
//    {
//        if (Condition(match.Groups[2].Value, long.Parse(match.Groups[3].Value)))
//        {
//            acc = long.Parse(match.Groups[1].Value) - acc;
//        }
//    }
//}

//Console.WriteLine(acc);

//return;

//bool Condition(string op, long limit) => op == "<" ? acc < limit : acc > limit;

//--- Part Two ---
using System.Text.RegularExpressions;

var instructions = File.ReadAllLines(@"..\..\..\Input.txt");

// 1. acc = acc + n
var add = new Regex(@"^acc = acc \+ (-?\d+)$");

// 2. acc = acc + n if acc <> m
var addIf = new Regex(@"^acc = acc \+ (-?\d+) if acc ([<>]) (-?\d+)$");

// 3. acc = n - acc
var sub = new Regex(@"^acc = (-?\d+) - acc$");

// 4. acc = n - acc if acc <> m
var subIf = new Regex(@"^acc = (-?\d+) - acc if acc ([<>]) (-?\d+)$");

// Run the program on ranges of acc values instead of single values
const long bound = 1000000000000000000L;

var ranges = new List<(long Lo, long Hi, long Count)> { (-bound, bound, 1) };

foreach (var instruction in instructions)
{
    Match match;

    if ((match = add.Match(instruction)).Success)
    {
        var n = long.Parse(match.Groups[1].Value);
        ranges = Merge(ranges.Select(r => Add(r, n)));
    }
    else if ((match = addIf.Match(instruction)).Success)
    {
        var n = long.Parse(match.Groups[1].Value);
        ranges = Conditional(ranges, match.Groups[2].Value, long.Parse(match.Groups[3].Value), r => Add(r, n));
    }
    else if ((match = sub.Match(instruction)).Success)
    {
        var n = long.Parse(match.Groups[1].Value);
        ranges = Merge(ranges.Select(r => Sub(r, n)));
    }
    else if ((match = subIf.Match(instruction)).Success)
    {
        var n = long.Parse(match.Groups[1].Value);
        ranges = Conditional(ranges, match.Groups[2].Value, long.Parse(match.Groups[3].Value), r => Sub(r, n));
    }
}

Console.WriteLine(ranges.Where(r => r is { Lo: <= 2026, Hi: >= 2026 }).Sum(r => r.Count));

return;

// acc = acc + n
static (long Lo, long Hi, long Count) Add((long Lo, long Hi, long Count) r, long n) => (r.Lo + n, r.Hi + n, r.Count);

// acc = n - acc
static (long Lo, long Hi, long Count) Sub((long Lo, long Hi, long Count) r, long n) => (n - r.Hi, n - r.Lo, r.Count);

// Split each range at the limit: apply the instruction to the part that meets the condition, keep the rest
static List<(long Lo, long Hi, long Count)> Conditional(List<(long Lo, long Hi, long Count)> input, string op, long limit, Func<(long Lo, long Hi, long Count), (long Lo, long Hi, long Count)> apply)
{
    var output = new List<(long Lo, long Hi, long Count)>();

    foreach (var r in input)
    {
        var (match, rest) = op == "<"
            ? ((r.Lo, Math.Min(r.Hi, limit - 1), r.Count), (Math.Max(r.Lo, limit), r.Hi, r.Count))
            : ((Math.Max(r.Lo, limit + 1), r.Hi, r.Count), (r.Lo, Math.Min(r.Hi, limit), r.Count));

        if (match.Item1 <= match.Item2)
        {
            output.Add(apply(match));
        }

        if (rest.Item1 <= rest.Item2)
        {
            output.Add(rest);
        }
    }

    return Merge(output);
}

// Turn overlapping ranges into disjoint ones, adding up counts where they overlap
static List<(long Lo, long Hi, long Count)> Merge(IEnumerable<(long Lo, long Hi, long Count)> input)
{
    // +count where a range starts, -count just after it ends
    var changes = new SortedDictionary<long, long>();

    foreach (var (lo, hi, count) in input)
    {
        changes[lo] = changes.GetValueOrDefault(lo) + count;
        changes[hi + 1] = changes.GetValueOrDefault(hi + 1) - count;
    }

    var result = new List<(long Lo, long Hi, long Count)>();
    long current = 0, start = 0;

    foreach (var (point, change) in changes)
    {
        if (current != 0)
        {
            // Extend the previous range if it touches this one and has the same count
            if (result.Count > 0 && result[^1].Hi == start - 1 && result[^1].Count == current)
            {
                result[^1] = (result[^1].Lo, point - 1, current);
            }
            else
            {
                result.Add((start, point - 1, current));
            }
        }

        current += change;
        start = point;
    }

    return result;
}
