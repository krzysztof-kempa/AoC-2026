//--- Day 9: Peaceful Parlor ---
//var input = File.ReadAllLines(@"..\..\..\Input.txt").Where(line => line.Length > 0).ToArray();

//var maxy = input.Length;
//var maxx = input[0].Length;

//const int up = 1, right = 2, down = 4, left = 8;

//var paths = new Dictionary<char, int>
//{
//    ['|'] = up | down,
//    ['-'] = left | right,
//    ['F'] = down | right,
//    ['7'] = down | left,
//    ['L'] = up | right,
//    ['J'] = up | left
//};

//var times = new Dictionary<char, long>
//{
//    ['|'] = 2,
//    ['-'] = 3,
//    ['F'] = 5,
//    ['7'] = 7,
//    ['L'] = 11,
//    ['J'] = 13
//};

//// For every tile keep the set of paths it could still be:
//// '#' -> empty set (never connects), known trace -> single shape, '.' -> all six paths
//var candidates = new List<char>[maxy][];

//for (var y = 0; y < maxy; y++)
//{
//    candidates[y] = new List<char>[maxx];

//    for (var x = 0; x < maxx; x++)
//    {
//        var tile = input[y][x];

//        candidates[y][x] = tile switch
//        {
//            '#' => [],
//            '.' => [.. paths.Keys],
//            _ => [tile],
//        };
//    }
//}

//(int dy, int dx, int dir, int opposite)[] neighbours =
//[
//    (-1, 0, up, down),
//    (0, 1, right, left),
//    (1, 0, down, up),
//    (0, -1, left, right),
//];

//// Narrow candidate sets until nothing changes
//var changed = true;

//while (changed)
//{
//    changed = false;

//    for (var y = 0; y < maxy; y++)
//    {
//        for (var x = 0; x < maxx; x++)
//        {
//            if (input[y][x] != '.')
//            {
//                continue;
//            }

//            var removed = candidates[y][x].RemoveAll(path => !Fits(y, x, paths[path]));

//            if (removed > 0)
//            {
//                changed = true;
//            }
//        }
//    }
//}

//long total = 0;

//for (var y = 0; y < maxy; y++)
//{
//    for (var x = 0; x < maxx; x++)
//    {
//        if (candidates[y][x].Count == 1)
//        {
//            var path = candidates[y][x][0];

//            total += times[path] * (1 + y + 1000L * x);
//        }
//    }
//}

//Console.WriteLine(total);

//return;

//// A shape fits if, in every direction, the neighbour still has at least one option that
//// connects back (when the shape points there) or at least one option that doesn't (when it doesn't).
//bool Fits(int y, int x, int mask)
//{
//    foreach (var (dy, dx, dir, opposite) in neighbours)
//    {
//        var ny = y + dy;
//        var nx = x + dx;
//        var connects = (mask & dir) != 0;

//        if (ny < 0 || ny >= maxy || nx < 0 || nx >= maxx)
//        {
//            if (connects)
//            {
//                return false;
//            }

//            continue;
//        }

//        var neighbour = candidates[ny][nx];

//        if (neighbour.Count == 0)
//        {
//            // Obstruction (empty set) never connects
//            if (connects)
//            {
//                return false;
//            }

//            continue;
//        }

//        var possible = neighbour.Any(shape => ((paths[shape] & opposite) != 0) == connects);

//        if (!possible)
//        {
//            return false;
//        }
//    }

//    return true;
//}

//--- Part Two ---
var input = File.ReadAllLines(@"..\..\..\Input.txt").Where(line => line.Length > 0).ToArray();

var maxy = input.Length;
var maxx = input[0].Length;

const int up = 1, right = 2, down = 4, left = 8;

var paths = new Dictionary<char, int>
{
    ['|'] = up | down,
    ['-'] = left | right,
    ['F'] = down | right,
    ['7'] = down | left,
    ['L'] = up | right,
    ['J'] = up | left
};

var times = new Dictionary<char, long>
{
    ['|'] = 2,
    ['-'] = 3,
    ['F'] = 5,
    ['7'] = 7,
    ['L'] = 11,
    ['J'] = 13
};

var candidates = new List<char>[maxy][];

for (var y = 0; y < maxy; y++)
{
    candidates[y] = new List<char>[maxx];

    for (var x = 0; x < maxx; x++)
    {
        var tile = input[y][x];

        candidates[y][x] = tile switch
        {
            '#' => [],
            '.' => [.. paths.Keys],
            _ => [tile],
        };
    }
}

(int dy, int dx, int dir, int opposite)[] neighbours =
[
    (-1, 0, up, down),
    (0, 1, right, left),
    (1, 0, down, up),
    (0, -1, left, right),
];

var traces = input.Sum(line => line.Count(c => c != '#'));

Solve();

long total = 0;

for (var y = 0; y < maxy; y++)
{
    for (var x = 0; x < maxx; x++)
    {
        if (candidates[y][x].Count == 1)
        {
            var path = candidates[y][x][0];

            total += times[path] * (1 + y + 1000L * x);
        }
    }
}

Console.WriteLine(total);

return;

// Part 1 narrowing, then guess one tile and repeat; undo the guess if it leads nowhere
bool Solve()
{
    if (!Narrow() || Loop())
    {
        return false;
    }

    // Find the undecided tile with the fewest options
    var (by, bx) = (-1, -1);

    for (var y = 0; y < maxy; y++)
    {
        for (var x = 0; x < maxx; x++)
        {
            if (candidates[y][x].Count > 1 && (by < 0 || candidates[y][x].Count < candidates[by][bx].Count))
            {
                (by, bx) = (y, x);
            }
        }
    }

    // Nothing left to guess: the board is solved
    if (by < 0)
    {
        return true;
    }

    foreach (var path in candidates[by][bx].ToList())
    {
        var saved = candidates.Select(row => row.Select(list => list.ToList()).ToArray()).ToArray();

        candidates[by][bx] = [path];

        if (Solve())
        {
            return true;
        }

        candidates = saved;
    }

    return false;
}

// True if decided traces already close a loop that doesn't include every trace
bool Loop()
{
    var visited = new bool[maxy, maxx];

    for (var sy = 0; sy < maxy; sy++)
    {
        for (var sx = 0; sx < maxx; sx++)
        {
            if (visited[sy, sx] || candidates[sy][sx].Count != 1)
            {
                continue;
            }

            // Walk along the traces until we get back to the start or reach an undecided tile
            var (y, x) = (sy, sx);
            var from = 0;
            var length = 0;

            while (candidates[y][x].Count == 1 && !visited[y, x])
            {
                visited[y, x] = true;
                length++;

                var mask = paths[candidates[y][x][0]];
                var (dy, dx, dir, opposite) = neighbours.First(neighbour => (mask & neighbour.dir) != 0 && neighbour.dir != from);

                (y, x) = (y + dy, x + dx);
                from = opposite;
            }

            if ((y, x) == (sy, sx) && length < traces)
            {
                return true;
            }
        }
    }

    return false;
}

// Same as Part 1, but returns false when a damaged trace has no possible shape left
bool Narrow()
{
    var changed = true;

    while (changed)
    {
        changed = false;

        for (var y = 0; y < maxy; y++)
        {
            for (var x = 0; x < maxx; x++)
            {
                if (input[y][x] != '.')
                {
                    continue;
                }

                var removed = candidates[y][x].RemoveAll(path => !Fits(y, x, paths[path]));

                if (removed > 0)
                {
                    changed = true;
                }

                if (candidates[y][x].Count == 0)
                {
                    return false;
                }
            }
        }
    }

    return true;
}

bool Fits(int y, int x, int mask)
{
    foreach (var (dy, dx, dir, opposite) in neighbours)
    {
        var ny = y + dy;
        var nx = x + dx;
        var connects = (mask & dir) != 0;

        if (ny < 0 || ny >= maxy || nx < 0 || nx >= maxx)
        {
            if (connects)
            {
                return false;
            }

            continue;
        }

        var neighbour = candidates[ny][nx];

        if (neighbour.Count == 0)
        {
            if (connects)
            {
                return false;
            }

            continue;
        }

        var possible = neighbour.Any(shape => ((paths[shape] & opposite) != 0) == connects);

        if (!possible)
        {
            return false;
        }
    }

    return true;
}
