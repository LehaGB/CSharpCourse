

int sum = await AddAsync(3, 5);
int product = await MultiplyAsync(sum, 2);

Console.WriteLine($"Сумма: {sum}, произведение: {product}");

async Task<int> MultiplyAsync(int sum, int n)
{
    await Task.Delay(1000);
    return sum * n;
}

async Task<int> AddAsync(int n1, int n2)
{
    await Task.Delay(1000);
    return n1 + n2;
}