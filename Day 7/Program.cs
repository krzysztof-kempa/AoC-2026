//--- Day 7: Lava Flows ---
//var lines = File.ReadAllLines(@"..\..\..\Input.txt");

//var instructions = new Dictionary<string, string[]>();
//var locations = new Dictionary<string, (int x, int y)>();

//foreach (var line in lines)
//{
//    var words = line.Split(' ');
//    instructions[words[0]] = words[2..];
//}

//var shovel = Locate("SHOVEL");

//Console.WriteLine($"{shovel.x},{shovel.y}");

//return;

//(int x, int y) Locate(string name)
//{
//    if (locations.TryGetValue(name, out var cached))
//    {
//        return cached;
//    }

//    var words = instructions[name];

//    (int x, int y) location;

//    switch (words[0])
//    {
//        case "at":
//            location = Parse(words[1]);
//            break;
//        case "between":
//        {
//            var a = Locate(words[1]);
//            var b = Locate(words[3]);

//            location = ((a.x + b.x) / 2, (a.y + b.y) / 2);
//            break;
//        }
//        default:
//        {
//            var offset = Parse(words[0]);
//            var from = Locate(words[2]);

//            location = (from.x + offset.x, from.y + offset.y);
//            break;
//        }
//    }

//    locations[name] = location;

//    return location;
//}

//static (int x, int y) Parse(string coordinates)
//{
//    var comma = coordinates.IndexOf(',');

//    return (int.Parse(coordinates[..comma]), int.Parse(coordinates[(comma + 1)..]));
//}

//--- Part Two ---
var lines = File.ReadAllLines(@"..\..\..\Input.txt");

var instructions = lines.Select(line => line.Split(' ')).ToList();

// Following instructions one by one (like part 1) is not enough here:
//   - some locations are only on the right side (never defined)
//   - some locations are defined more than once
// So every instruction is treated as an equation and all of them are solved together.

// Every location name gets its own column in the matrix. X is the last column (see elimination below)
var names = instructions
    .SelectMany(words => words[2] switch
    {
        "at" => [words[0]],
        "between" => new[] { words[0], words[3], words[5] },
        _ => [words[0], words[4]]
    })
    .Distinct()
    .OrderBy(name => name == "X")
    .ToList();

var column = names.Index().ToDictionary(name => name.Item, name => name.Index);

// Two extra columns at the end for the right side of the equation (x and y value)
var x = names.Count;
var y = names.Count + 1;

// Every instruction is one row (equation). The x and y axes have the same coefficients,
// only the right side differs, so both are solved at once:
//   N is at a,b           =>   N          = (a, b)
//   N is dx,dy from F     =>   N - F      = (dx, dy)
//   N is between A and B  =>   N = (A + B) / 2
//                         =>   2N - A - B = (0, 0)       (multiplied by 2, so it stays int)
//
// Example: "B is +17,-161 from A" becomes the row
//   columns:  A   B  ...  |  x    y
//   row:     -1   1  ...  |  17  -161
var matrix = new int[instructions.Count][];

for (var i = 0; i < instructions.Count; i++)
{
    var words = instructions[i];
    var row = matrix[i] = new int[names.Count + 2];

    switch (words[2])
    {
        case "at":
            row[column[words[0]]] += 1;
            (row[x], row[y]) = Parse(words[3]);
            break;
        case "between":
            row[column[words[0]]] += 2;
            row[column[words[3]]] -= 1;
            row[column[words[5]]] -= 1;
            break;
        default:
            row[column[words[0]]] += 1;
            row[column[words[4]]] -= 1;
            (row[x], row[y]) = Parse(words[2]);
            break;
    }
}

// Gauss-Jordan elimination. Go column by column (location by location):
//   1. pick one row that still contains this location - the pivot row
//   2. remove this location from all other rows using the pivot row
// Afterwards every location is in at most one row.
//
// X is the last column, so when its turn comes every other location that could be
// removed is already gone. The row with X is left as:
//   coefficient * X = (x, y)   =>   X = (x / coefficient, y / coefficient)
//
// "rank" = number of rows already used as pivot rows (moved to the top of the matrix)
var rank = 0;

for (var col = 0; col < names.Count; col++)
{
    // Search only rows not used yet; if none contain this location, nothing to remove
    var found = Array.FindIndex(matrix, rank, row => row[col] != 0);

    if (found < 0)
    {
        continue;
    }

    // Move the pivot row up, so it is never picked again
    (matrix[rank], matrix[found]) = (matrix[found], matrix[rank]);

    var pivot = matrix[rank];

    foreach (var row in matrix)
    {
        if (row == pivot || row[col] == 0)
        {
            continue;
        }

        // a = location in pivot row, b = location in this row
        //   row * a - pivot * b   =>   location: b * a - a * b = 0
        // Example (location A, a = 2, b = -1):
        //   pivot:    2A - B - C   = (0, 0)
        //   row:      -A + D       = (5, 7)
        //   row * 2 - pivot * -1:
        //             -2A + 2D     = (10, 14)
        //           + 2A - B - C   = (0, 0)
        //           = 2D - B - C   = (10, 14)     <- A removed
        // Multiplying instead of dividing keeps everything int
        var (a, b) = (pivot[col], row[col]);
        var divisor = 0;

        for (var c = 0; c < row.Length; c++)
        {
            row[c] = row[c] * a - pivot[c] * b;
            divisor = Gcd(divisor, row[c]);
        }

        // Multiplying makes numbers grow every step, so divide the whole row by the
        // greatest common divisor of all its numbers - same equation, smaller numbers:
        //   4D - 2B - 6C = (10, 14)   =>   2D - B - 3C = (5, 7)
        if (divisor > 1)
        {
            for (var c = 0; c < row.Length; c++)
            {
                row[c] /= divisor;
            }
        }
    }

    rank++;
}

// Only one row still contains X and it has no other locations:
//   coefficient * X = (x, y)
var barrel = matrix.Single(row => row[column["X"]] != 0);
var coefficient = barrel[column["X"]];

Console.WriteLine($"{barrel[x] / coefficient},{barrel[y] / coefficient}");

return;

static int Gcd(int a, int b)
{
    while (true)
    {
        if (b == 0)
        {
            return Math.Abs(a);
        }

        var aa = a;
        a = b;
        b = aa % b;
    }
}

static (int x, int y) Parse(string coordinates)
{
    var comma = coordinates.IndexOf(',');

    return (int.Parse(coordinates[..comma]), int.Parse(coordinates[(comma + 1)..]));
}
