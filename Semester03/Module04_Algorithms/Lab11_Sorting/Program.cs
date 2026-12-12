using System.Diagnostics;

int n = 50_000;

Random rnd = new Random(42);

int[] original = new int[n];
for (int i = 0; i < n; i++)
{
    original[i] = rnd.Next(0, 100_000);
}

int[] forBubble = (int[])original.Clone();

Stopwatch sw = Stopwatch.StartNew();
BubbleSort(forBubble);
sw.Stop();

Console.WriteLine($"Пузырёк: {sw.ElapsedMilliseconds} мс");

Stopwatch sw2 = Stopwatch.StartNew();
var sorted = original.OrderBy(x => x).ToArray();
sw2.Stop();
Console.WriteLine($"OrderBy: {sw2.ElapsedMilliseconds} мс");

Console.WriteLine($"Совпадают? {forBubble.SequenceEqual(sorted)}");


void BubbleSort(int[] arr)
{
    int len = arr.Length;
    for (int i = 0; i < len - 1; i++)
    {
        for (int j = 0; j < len - 1 - i; j++)
        {
            if (arr[j] > arr[j + 1])
            {
                int tmp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = tmp;
            }
        }
    }
}