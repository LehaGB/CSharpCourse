

Console.WriteLine("Начало работы");

var task = DoWorkAsync();
Console.WriteLine("Делаю другое, пока идёт операция");
await task;

Console.WriteLine("Конец работы");



async Task DoWorkAsync()
{
    Console.WriteLine("Начинаю долгую операцию...");
    await Task.Delay(8000);
    Console.WriteLine("Долгая операция завершена");
}
