//--- Day 4: Perilous Pier ---
//var barcodes = File.ReadAllLines(@"..\..\..\Input.txt");

//var total = barcodes.Sum(Count);

//Console.WriteLine(total);

//return;

//static int Count(string barcode)
//{
//    for (var length = 1; length < barcode.Length; length++)
//    {
//        if (Check(barcode, length))
//        {
//            return length;
//        }
//    }

//    return barcode.Length;
//}

//static bool Check(string barcode, int length)
//{
//    var instruction = new char[length];

//    for (var i = 0; i < barcode.Length; i++)
//    {
//        if (barcode[i] == '?')
//        {
//            continue;
//        }

//        var index = i % length;

//        if (instruction[index] == '\0')
//        {
//            instruction[index] = barcode[i];
//        }
//        else if (instruction[index] != barcode[i])
//        {
//            return false;
//        }
//    }

//    return true;
//}

//--- Part Two ---
var barcode = File.ReadAllText(@"..\..\..\Input.txt").Replace("\r\n", "");

Console.WriteLine(Count(barcode));

return;

static int Count(string barcode)
{
    for (var length = 1; length < barcode.Length; length++)
    {
        if (Check(barcode, length))
        {
            return length;
        }
    }

    return barcode.Length;
}

static bool Check(string barcode, int length)
{
    var instruction = new char[length];

    for (var i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?')
        {
            continue;
        }

        var index = i % length;

        if (instruction[index] == '\0')
        {
            instruction[index] = barcode[i];
        }
        else if (instruction[index] != barcode[i])
        {
            return false;
        }
    }

    return true;
}
