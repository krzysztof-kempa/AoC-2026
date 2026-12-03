//--- Day 3: Foggy Forest ---
//var map = File.ReadAllLines(@"..\..\..\Input.txt");

//var maxY = map.Length;
//var maxX = map[0].Length;

//var squares = 0;

//for (var y = 0; y < maxY - 1; y++)
//{
//    for (var x = 0; x < maxX - 1; x++)
//    {
//        if (map[y][x] == '#')
//        {
//            for (var a = 1; y + a < maxY && x + a < maxX; a++)
//            {
//                if (map[y + a][x] == '#' &&
//                    map[y][x + a] == '#' &&
//                    map[y + a][x + a] == '#')
//                {
//                    squares++;
//                }
//            }
//        }
//    }
//}

//Console.WriteLine(squares);

//--- Part Two ---
var map = File.ReadAllLines(@"..\..\..\Input.txt");

var maxY = map.Length;
var maxX = map[0].Length;

var squares = 0;

for (var y = 0; y < maxY - 1; y++)
{
    for (var x = 0; x < maxX - 1; x++)
    {
        if (map[y][x] == '#')
        {
            for (var a = 0; y + a < maxY; a++)
            {
                for (var b = 1; x + b < maxX; b++)
                {
                    if (y + a + b >= maxY)
                    {
                        break;
                    }

                    if (x - a < 0)
                    {
                        break;
                    }

                    if (x + b >= maxX)
                    {
                        break;
                    }

                    if (map[y + a][x + b] == '#' &&
                        map[y + a + b][x + b - a] == '#' &&
                        map[y + b][x - a] == '#')
                    {
                        squares++;
                    }
                }
            }
        }
    }
}

Console.WriteLine(squares);
