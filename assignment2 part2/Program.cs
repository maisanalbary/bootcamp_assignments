// to count how many times each letter appears
Console.WriteLine(" enter your input");
string input = Console.ReadLine();
Dictionary<char, int> counterChar = new Dictionary<char, int>();

foreach (var item in input)
{
    if (counterChar.ContainsKey(item))
    {
        counterChar[item]++;
    }
    else { counterChar[item] = 1; }
}

// print the letters repeated more than two times 
foreach (var item in counterChar)
{
    if (item.Value > 2)
    {
        Console.WriteLine($"{item.Key} : {item.Value}");
    }
}
