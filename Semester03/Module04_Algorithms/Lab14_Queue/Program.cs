
Queue<string> queue = new Queue<string>();

queue.Enqueue("Иван");
queue.Enqueue("Петр");
queue.Enqueue("Анна");

Console.WriteLine($"Первый в очереди: {queue.Peek()}");
Console.WriteLine($"После Peek в очереди: {queue.Count}");
Console.WriteLine();

while(queue.Count > 0)
{
    Console.WriteLine($"Принят : {queue.Dequeue()}");

}
Console.WriteLine();
Console.WriteLine($"Очередь пуста: {queue.Count}");
