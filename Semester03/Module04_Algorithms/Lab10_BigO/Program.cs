using System.Diagnostics;

int n = 10_000_000;

List<int> list = new List<int>();

for (int i = 0; i < n; i++)
{
    list.Add(i);
}

Dictionary<int, int> dict = new Dictionary<int, int>();

for (int i = 0; i < n; i++)
{
    dict[i] = i;
}

Stopwatch st = Stopwatch.StartNew();

bool foundInList = list.Contains(n - 1);
st.Stop();
Console.WriteLine($"List: {foundInList}, время: {st.ElapsedTicks} тикс");

dict.ContainsKey(0);
st.Restart();
bool foundInDict = dict.ContainsKey(n - 1);
st.Stop();
Console.WriteLine($"Dictionary: {foundInDict}, время: {st.ElapsedTicks} тикс");

