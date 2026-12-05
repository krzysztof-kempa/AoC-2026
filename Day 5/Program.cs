//--- Day 5: Rhythmic Factory ---
//var buttons = File.ReadAllText(@"..\..\..\Input.txt").Replace("[", "").Replace("]", "").Split(" ");

//var numbers = new HashSet<int> { 0 };

//foreach (var first in buttons)
//{
//    var one = Press(first, 0);
//    numbers.Add(one);

//    foreach (var second in buttons)
//    {
//        var two = Press(second, one);
//        numbers.Add(two);

//        foreach (var third in buttons)
//        {
//            var three = Press(third, two);
//            numbers.Add(three);
//        }
//    }
//}

//Console.WriteLine(numbers.Sum());

//return;

//static int Press(string button, int value)
//{
//    if (button.StartsWith("*"))
//    {
//        return value * int.Parse(button[1..]);
//    }

//    if (button.StartsWith("/"))
//    {
//        return value / int.Parse(button[1..]);
//    }

//    if (button.Contains("->"))
//    {
//        return int.Parse(value.ToString().Replace(button[..1], button[^1..]));
//    }

//    if (button == "oct")
//    {
//        return int.Parse(Convert.ToString(value, 8));
//    }

//    if (button == "bksp")
//    {
//        return value > 9 ? value / 10 : 0;
//    }

//    var number = int.Parse(button);
//    return value > 0 ? value * 10 + number : number;
//}

//--- Part Two ---
var buttons = File.ReadAllText(@"..\..\..\Input.txt").Replace("[", "").Replace("]", "").Split(" ");

var numbers = new HashSet<int> { 0 };
var queue = new Queue<int>([0]);

while (queue.Count > 0)
{
    var current = queue.Dequeue();

    foreach (var button in buttons)
    {
        var next = Press(button, current);

        if (next <= 9999 && numbers.Add(next))
        {
            queue.Enqueue(next);
        }
    }
}

Console.WriteLine(numbers.Sum());

return;

static int Press(string button, int value)
{
    if (button.StartsWith("*"))
    {
        return value * int.Parse(button[1..]);
    }

    if (button.StartsWith("/"))
    {
        return value / int.Parse(button[1..]);
    }

    if (button.Contains("->"))
    {
        return int.Parse(value.ToString().Replace(button[..1], button[^1..]));
    }

    if (button == "oct")
    {
        return int.Parse(Convert.ToString(value, 8));
    }

    if (button == "bksp")
    {
        return value > 9 ? value / 10 : 0;
    }

    var number = int.Parse(button);
    return value > 0 ? value * 10 + number : number;
}
