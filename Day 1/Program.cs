//--- Day 1: Dusty Shed ---
//var items = File.ReadAllLines(@"..\..\..\Input.txt");

//var lookup = new Dictionary<int, int>();

//foreach (var item in items)
//{
//    var id = int.Parse(item);

//    if (!lookup.TryAdd(id, 1))
//    {
//        lookup[id]++;
//    }
//}

//var sorted = lookup.OrderByDescending(id => id.Value).ToArray();
//var result = sorted[0].Key * sorted[1].Key * sorted[2].Key;

//Console.WriteLine(result);

//--- Part Two ---
var items = File.ReadAllLines(@"..\..\..\Input.txt");

var lookup = new Dictionary<int, int>();

foreach (var item in items)
{
    var id = int.Parse(item);

    if (!lookup.TryAdd(id, 1))
    {
        lookup[id]++;
    }
}

var sorted = lookup.OrderBy(id => id.Value).ToArray();
var result = sorted[0].Key * sorted[1].Key * sorted[2].Key;

Console.WriteLine(result);
