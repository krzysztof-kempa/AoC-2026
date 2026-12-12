//--- Day 12: Unfathomable Workshop ---
var input = File.ReadAllText(@"..\..\..\Input.txt");

var templates = new Dictionary<char, string[]>();
var rooms = new Dictionary<char, string[]>();

foreach (var room in input.Split("Room \"", StringSplitOptions.RemoveEmptyEntries))
{
    var parts = room.Split("\r\n\r\n", StringSplitOptions.RemoveEmptyEntries);

    templates[parts[0][0]] = parts[1].Split("\r\n");
    rooms[parts[0][0]] = parts[2].Split("\r\n");
}

const int expansions = 8;

var size = templates['T'].Length;

// Doors: 0 = up, 1 = right, 2 = down, 3 = left (opposite door is (door + 2) % 4)
var moves = new List<(int, int)>
{
    (-1, 0),
    (0, 1),
    (1, 0),
    (0, -1)
};

// All we need per block is the steps between its 4 doors (-1 if not connected)
var steps = rooms.ToDictionary(room => room.Key, room => Room(room.Value));

// Build each level from the one below: a block is a template of smaller blocks
for (var level = 1; level <= expansions + 1; level++)
{
    var inside = steps;

    steps = templates.ToDictionary(template => template.Key, template => Block(template.Value, inside));
}

Console.WriteLine(steps['T'][3][1]);

return;

// Steps between the doors of a template filled with smaller blocks
long[][] Block(string[] template, Dictionary<char, long[][]> inside)
{
    var result = new long[4][];

    for (var door = 0; door < 4; door++)
    {
        var (sy, sx) = Middle(door, size);

        // Dijkstra over (block y, block x, door)
        var distances = new Dictionary<(int, int, int), long> { [(sy, sx, door)] = 0 };
        var queue = new PriorityQueue<(int, int, int), long>();

        queue.Enqueue((sy, sx, door), 0);

        while (queue.TryDequeue(out var state, out var cost))
        {
            if (cost > distances[state])
            {
                continue;
            }

            var (y, x, d) = state;

            var next = new List<((int, int, int), long)>();

            // Walk through the block to one of its other doors
            for (var other = 0; other < 4; other++)
            {
                if (inside[template[y][x]][d][other] >= 0)
                {
                    next.Add(((y, x, other), cost + inside[template[y][x]][d][other]));
                }
            }

            // Step through the door into the neighbouring block
            var (dy, dx) = moves[d];

            var ny = y + dy;
            var nx = x + dx;

            if (ny >= 0 && nx >= 0 && ny < size && nx < size)
            {
                next.Add(((ny, nx, (d + 2) % 4), cost + 1));
            }

            foreach (var (position, distance) in next)
            {
                if (distances.TryGetValue(position, out var known) && known <= distance)
                {
                    continue;
                }

                distances[position] = distance;
                queue.Enqueue(position, distance);
            }
        }

        result[door] = new long[4];

        for (var other = 0; other < 4; other++)
        {
            var (ey, ex) = Middle(other, size);

            result[door][other] = other != door && distances.TryGetValue((ey, ex, other), out var distance) ? distance : -1;
        }
    }

    return result;
}

// BFS from each door of a room to find the steps to the other doors
long[][] Room(string[] map)
{
    var length = map.Length;

    var result = new long[4][];

    for (var door = 0; door < 4; door++)
    {
        var start = Middle(door, length);

        var distances = new Dictionary<(int, int), long> { [start] = 0 };
        var queue = new Queue<(int, int)>();

        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var (y, x) = queue.Dequeue();

            foreach (var (dy, dx) in moves)
            {
                var ny = y + dy;
                var nx = x + dx;

                if (ny < 0 || nx < 0 || ny >= length || nx >= length ||
                    map[ny][nx] == '#' ||
                    distances.ContainsKey((ny, nx)))
                {
                    continue;
                }

                distances[(ny, nx)] = distances[(y, x)] + 1;
                queue.Enqueue((ny, nx));
            }
        }

        result[door] = new long[4];

        for (var other = 0; other < 4; other++)
        {
            result[door][other] = other != door ? distances.GetValueOrDefault(Middle(other, length), -1) : -1;
        }
    }

    return result;
}

// Position of the door in the middle of a side
static (int, int) Middle(int door, int length) => door switch
{
    0 => (0, length / 2),
    1 => (length / 2, length - 1),
    2 => (length - 1, length / 2),
    _ => (length / 2, 0)
};
