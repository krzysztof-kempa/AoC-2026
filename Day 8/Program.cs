//--- Day 8: Word Pass ---
//var input = File.ReadAllLines(@"..\..\..\Input.txt");

//var seed = input[0][(input[0].IndexOf(':') + 2)..];
//var start = int.Parse(input[1][(input[1].IndexOf(':') + 2)..]) - 1;
//var length = int.Parse(input[2][(input[2].IndexOf(':') + 2)..]);

//var extended = seed;
//var step = 1;

//while (extended.Length < start + length)
//{
//    var part = extended.Substring(step - 1, step);
//    extended += new string(part.Reverse().ToArray());

//    step++;
//}

//Console.WriteLine(extended.AsSpan(start, length));

//--- Part Two ---
var input = File.ReadAllLines(@"..\..\..\Input.txt");

var seed = input[0][(input[0].IndexOf(':') + 2)..];
var start = long.Parse(input[1][(input[1].IndexOf(':') + 2)..]) - 1 + 100000000000000;
var length = int.Parse(input[2][(input[2].IndexOf(':') + 2)..]);

var password = string.Empty;

for (var i = 0; i < length; i++)
{
    password += CharAt(start + i);
}

Console.WriteLine(password);

return;

// After a given step the string is Length(step) = seed.Length + step * (step + 1) / 2 letters long.
// That step appends its letters at positions [Length(step - 1), Length(step)), copied in reverse from [step - 1, 2 * step - 1).
// So the letter at a given offset in that block was copied from position (step - 1) + (step - 1 - offset).
// Keep jumping back to that source position until it lands inside the seed.

long Length(long step)
{
    return seed.Length + step * (step + 1) / 2;
}

char CharAt(long position)
{
    while (position >= seed.Length)
    {
        var step = (long)Math.Sqrt(2.0 * (position - seed.Length));

        while (step > 1 && Length(step - 1) > position)
        {
            step--;
        }

        while (Length(step) <= position)
        {
            step++;
        }

        var offset = position - Length(step - 1);

        position = (step - 1) + (step - 1 - offset);
    }

    return seed[(int)position];
}
