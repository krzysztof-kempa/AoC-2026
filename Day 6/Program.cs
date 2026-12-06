//--- Day 6: Obscured Airfield ---
//var lines = File.ReadAllLines(@"..\..\..\Input.txt");

//var map = new Dictionary<string, HashSet<string>>();

//foreach (var line in lines)
//{
//    var dash = line.IndexOf('-');

//    var light = line[..dash];
//    var connections = line[(dash + 1)..].Split(',');

//    foreach (var connection in connections)
//    {
//        map.TryAdd(light, []);
//        map.TryAdd(connection, []);

//        map[light].Add(connection);
//        map[connection].Add(light);
//    }
//}

//var corners = map.Keys.Where(light => map[light].Count == 2).ToList();

//var middle = map.Keys.Single(light =>
//    corners.Select(Distances).ToList().Select(distance => distance[light]).Distinct().Count() == 1);

//Console.WriteLine(middle);

//return;

//Dictionary<string, int> Distances(string start)
//{
//    var distances = new Dictionary<string, int> { [start] = 0 };
//    var queue = new Queue<string>();

//    queue.Enqueue(start);

//    while (queue.Count > 0)
//    {
//        var light = queue.Dequeue();

//        foreach (var connection in map[light])
//        {
//            if (distances.TryAdd(connection, distances[light] + 1))
//            {
//                queue.Enqueue(connection);
//            }
//        }
//    }

//    return distances;
//}

//--- Part Two ---
var lines = File.ReadAllLines(@"..\..\..\Input.txt");

var map = new Dictionary<string, HashSet<string>>();

foreach (var line in lines)
{
    var dash = line.IndexOf('-');

    var light = line[..dash];
    var connections = line[(dash + 1)..].Split(',');

    foreach (var connection in connections)
    {
        map.TryAdd(light, []);
        map.TryAdd(connection, []);

        map[light].Add(connection);
        map[connection].Add(light);
    }
}

var corners = map.Keys.Where(light => map[light].Count == 2).ToList();

var fromA = Distances(corners[0]);
var size = corners.Skip(1).Min(corner => fromA[corner]);
var fromB = Distances(corners.First(corner => fromA[corner] == size));

(long X, long Y) p1 = (47, 30), p2 = (29, 59), p3 = (56, 35);

// Corner A = (0, 0), corner B = (0, size). For any light:
//   fromA = row + col
//   fromB = row + (size - col)
// => col = (fromA - fromB + size) / 2
//    row = fromA - col
(long Row, long Col) Grid(string light)
{
    var col = (fromA[light] - fromB[light] + size) / 2;
    return (fromA[light] - col, col);
}

var g1 = Grid("1");
var g2 = Grid("2");
var g3 = Grid("3");

// Real position = P1 + dRow * U + dCol * V
//   U = real step along a row, V = real step along a column
//
// Lights 2 and 3 give two equations (d = real offset from light 1):
//   a1 * U + b1 * V = d1     (light 2)
//   a2 * U + b2 * V = d2     (light 3)
//
// Cramer's rule:
//   determinant = a1 * b2 - a2 * b1
//   U = (b2 * d1 - b1 * d2) / determinant
//   V = (a1 * d2 - a2 * d1) / determinant
var (a1, b1) = (g2.Row - g1.Row, g2.Col - g1.Col);
var (a2, b2) = (g3.Row - g1.Row, g3.Col - g1.Col);

var determinant = a1 * b2 - a2 * b1;

var l = Grid("2026");
var (dr, dc) = (l.Row - g1.Row, l.Col - g1.Col);

// One coordinate (X or Y) of light 2026; q1, q2, q3 = that coordinate of lights 1, 2, 3
//   result = q1 + dr * U + dc * V
//          = q1 + [dr * (b2 * d1 - b1 * d2) + dc * (a1 * d2 - a2 * d1)] / determinant
//                 \_____________________ numerator ___________________/
// Divide only once at the end, because U and V on their own may be fractions
long Axis(long q1, long q2, long q3)
{
    var (d1, d2) = (q2 - q1, q3 - q1);
    var numerator = dr * (b2 * d1 - b1 * d2) + dc * (a1 * d2 - a2 * d1);

    return q1 + numerator / determinant;
}

Console.WriteLine($"{Axis(p1.X, p2.X, p3.X)},{Axis(p1.Y, p2.Y, p3.Y)}");

return;

Dictionary<string, int> Distances(string start)
{
    var distances = new Dictionary<string, int> { [start] = 0 };
    var queue = new Queue<string>();

    queue.Enqueue(start);

    while (queue.Count > 0)
    {
        var light = queue.Dequeue();

        foreach (var connection in map[light])
        {
            if (distances.TryAdd(connection, distances[light] + 1))
            {
                queue.Enqueue(connection);
            }
        }
    }

    return distances;
}
