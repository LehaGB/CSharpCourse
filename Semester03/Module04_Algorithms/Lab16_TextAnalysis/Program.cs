
string text = "Война и мир - это не просто роман. Это эпопея о войне и мире.";

List<string> words = text
    .Replace(".", "")
    .Replace("-", "")
    .ToLower()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .ToList();

foreach (var item in words)
{
    Console.WriteLine(item);  
}

Console.WriteLine();
HashSet<string> unique = new HashSet<string>(words);
Console.WriteLine($"\nУникальных слов: {unique.Count}");
foreach (string w in unique)
{
    Console.WriteLine(w);
}
Console.WriteLine();

Dictionary<string, int> freq = new Dictionary<string, int>();

foreach (string w in words)
{
    if (freq.ContainsKey(w))
    {
        freq[w]++;
    }
    else
    {
        freq[w] = 1;
    }
}
Console.WriteLine("\n=== Частоты ===");
foreach (var pair in freq)
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
}

Console.WriteLine("\n=== Топ-3 ===");

var top3 = freq
    .OrderByDescending(p => p.Value)
    .Take(3)
    .ToList();

foreach (var p in top3)
{
    Console.WriteLine($"{p.Key} : {p.Value}");
}

double avgLen = words.Average(w => w.Length);
Console.WriteLine($"\nСредняя длина слова: {avgLen:F2}");