using System.Diagnostics;

int n = 1_000_000;
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    arr[i] = i;
}
int target = n - 1;

// --- Линейный ---
Stopwatch sw = Stopwatch.StartNew();
int linearResult = LinearSearch(arr, target);
sw.Stop();
Console.WriteLine($"Линейный: индекс {linearResult}, {sw.ElapsedTicks} тиков");


// --- Бинарный ---
sw.Restart();
int binaryResult = BinarySearch(arr, target);
sw.Stop();
Console.WriteLine($"Бинарный: индекс {binaryResult}, {sw.ElapsedTicks} тиков");


int LinearSearch(int[] a , int t)
{
    for (int i = 0; i < a.Length; i++)
    {
        if (a[i] == t)
        {
            return i;
        }    
    }
    return -1;
}

int BinarySearch(int[] a, int t)
{
    int left = 0;
    int right = a.Length - 1;

    while(left <= right)
    {
        int mid = left + (right - left) / 2;

        if (a[mid] == t)
        {
            return mid;
        }
        if (a[mid] < t)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }
    return -1;
}

