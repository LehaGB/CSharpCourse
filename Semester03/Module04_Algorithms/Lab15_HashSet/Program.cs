List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5, 1, 6, 3 };

HashSet<int> unique = new HashSet<int>(numbers);

HashSet<int> see = new HashSet<int>();

foreach (var item in numbers)
{
    if (!see.Add(item))
    {
        Console.WriteLine($"Дубликат: {item}");
    }
}

Console.WriteLine($"Было: {numbers.Count}");   
Console.WriteLine($"Стало: {unique.Count}");   

foreach (int n in unique)
{
    Console.Write($"{n} ");    
}