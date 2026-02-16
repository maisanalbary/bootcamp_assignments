//count how many times each char is repeated

string str = "successfully";
Dictionary<char, int> dic = new Dictionary<char, int>();
foreach (var item in str)
{
    dic[item] = 0;
    for (int i = 0; i < str.Length; i++)
        if (item == str[i])
        {
            dic[item] += 1;
        }
    Console.WriteLine($"value of  {item} is {dic[item]}");
}
