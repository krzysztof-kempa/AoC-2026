//--- Day 2: Fulminating Farmland ---
//var program = File.ReadAllText(@"..\..\..\Input.txt");

//char[] pattern = ['r', 'o', 'y', 'g', 'b', 'v'];

//var distance = 0;
//var index = 0;

//foreach (var instruction in program)
//{
//    do
//    {
//        if (index < 5)
//        {
//            index++;
//        }
//        else
//        {
//            index = 0;
//        }

//        distance++;
//    } while (instruction != pattern[index]);
//}

//Console.WriteLine(distance);

//--- Part Two ---
var program = File.ReadAllText(@"..\..\..\Input.txt");

char[] pattern = ['r', 'v', 'b', 'g', 'y', 'o'];

var counts = new Dictionary<char, int>();

foreach (var instruction in program)
{
    if (!counts.TryAdd(instruction, 1))
    {
        counts[instruction]++;
    }
}

var distance = 0;
var next = 6;

for (var i = 0; i < 6; i++)
{
    if (counts.TryGetValue(pattern[i], out var count))
    {
        distance += next + (6 * (count - 1));
        next = 5;
    }
    else
    {
        next--;
    }
}

Console.WriteLine(distance);
