//--- Day 10: Icy Expanse ---
//var input = File.ReadAllText(@"..\..\..\Input.txt");

//var regions = input.Split("\r\n\r\n").Select(region => region.Split("\r\n").Select(line => line.ToCharArray()).ToArray()).ToArray();

//var moves = new List<(int, int)>
//{
//    (1, 0),
//    (0, 1),
//    (-1, 0),
//    (0, -1)
//};

//long product = 1;

//foreach (var map in regions)
//{
//    var rows = map.Length - 1;
//    var cols = map[0].Length - 1;

//    var total = 0;

//    for (var y = 0; y <= rows; y++)
//    {
//        for (var x = 0; x <= cols; x++)
//        {
//            if (map[y][x] == '@')
//            {
//                total += Shelter(map, y, x);
//            }
//        }
//    }

//    product *= total;
//}

//Console.WriteLine(product);

//return;

//int Shelter(char[][] map, int sy, int sx)
//{
//    var rows = map.Length - 1;
//    var cols = map[0].Length - 1;

//    var queue = new Queue<(int, int, int)>();
//    var seen = new HashSet<(int, int)>();

//    queue.Enqueue((sy, sx, 0));
//    seen.Add((sy, sx));

//    var steps = -1;

//    while (queue.Count > 0)
//    {
//        var (y, x, cost) = queue.Dequeue();

//        if (map[y][x] == 'S' && steps < 0)
//        {
//            steps = cost;
//        }

//        foreach (var (dy, dx) in moves)
//        {
//            var ny = y + dy;
//            var nx = x + dx;

//            if (ny < 0 || nx < 0 || ny > rows || nx > cols ||
//                map[ny][nx] == '#' ||
//                seen.Contains((ny, nx)))
//            {
//                continue;
//            }

//            queue.Enqueue((ny, nx, cost + 1));
//            seen.Add((ny, nx));
//        }
//    }

//    return steps;
//}

//--- Part Two ---
var input = File.ReadAllText(@"..\..\..\Input.txt").Trim();

var regions = input.Split("\r\n\r\n").Select(region => region.Split("\r\n").Select(line => line.ToCharArray()).ToArray()).ToArray();

var moves = new List<(int, int)>
{
    (1, 0),
    (0, 1),
    (-1, 0),
    (0, -1)
};

long product = 1;

foreach (var map in regions)
{
    product *= Broadcast(map);
}

Console.WriteLine(product);

return;

int Broadcast(char[][] map)
{
    var rows = map.Length - 1;
    var cols = map[0].Length - 1;

    var robots = new List<(int, int)>();

    for (var y = 0; y <= rows; y++)
    {
        for (var x = 0; x <= cols; x++)
        {
            if (map[y][x] == '@')
            {
                robots.Add((y, x));
            }
        }
    }

    // Distance from every cell to the nearest shelter (BFS from all shelters at once)
    var distances = new int[rows + 1][];
    var shelters = new Queue<(int, int)>();

    for (var y = 0; y <= rows; y++)
    {
        distances[y] = new int[cols + 1];

        for (var x = 0; x <= cols; x++)
        {
            distances[y][x] = -1;

            if (map[y][x] == 'S')
            {
                distances[y][x] = 0;
                shelters.Enqueue((y, x));
            }
        }
    }

    while (shelters.Count > 0)
    {
        var (y, x) = shelters.Dequeue();

        foreach (var (dy, dx) in moves)
        {
            var ny = y + dy;
            var nx = x + dx;

            if (ny < 0 || nx < 0 || ny > rows || nx > cols ||
                map[ny][nx] == '#' ||
                distances[ny][nx] != -1)
            {
                continue;
            }

            distances[ny][nx] = distances[y][x] + 1;
            shelters.Enqueue((ny, nx));
        }
    }

    // The robot farthest from a shelter needs at least that many instructions,
    // so states with the lowest "cost + farthest robot" are tried first
    var queue = new PriorityQueue<((int, int)[], int), int>();
    var seen = new HashSet<Int128>();

    queue.Enqueue(([.. robots], 0), Farthest([.. robots]));

    while (queue.Count > 0)
    {
        var (positions, cost) = queue.Dequeue();

        if (!seen.Add(Key(positions)))
        {
            continue;
        }

        if (positions.All(position => map[position.Item1][position.Item2] == 'S'))
        {
            return cost;
        }

        foreach (var (dy, dx) in moves)
        {
            var next = new (int, int)[positions.Length];

            for (var r = 0; r < positions.Length; r++)
            {
                var (y, x) = positions[r];

                var ny = y + dy;
                var nx = x + dx;

                if (ny < 0 || nx < 0 || ny > rows || nx > cols ||
                    map[ny][nx] == '#')
                {
                    next[r] = (y, x);
                }
                else
                {
                    next[r] = (ny, nx);
                }
            }

            if (seen.Contains(Key(next)))
            {
                continue;
            }

            queue.Enqueue((next, cost + 1), cost + 1 + Farthest(next));
        }
    }

    return -1;

    int Farthest((int, int)[] positions)
    {
        return positions.Max(position => distances[position.Item1][position.Item2]);
    }

    Int128 Key((int, int)[] positions)
    {
        Int128 key = 0;

        foreach (var (y, x) in positions)
        {
            key = key * ((rows + 1) * (cols + 1)) + y * (cols + 1) + x;
        }

        return key;
    }
}
