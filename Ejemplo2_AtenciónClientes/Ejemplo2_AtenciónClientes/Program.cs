using System.Security.Principal;

Queue<string> serviceQueue = new Queue<string>();

serviceQueue.Enqueue("Cliente A");
serviceQueue.Enqueue("Cliente B");
serviceQueue.Enqueue("Cliente C");
serviceQueue.Enqueue("Cliente D");

Console.WriteLine("Cola inicial:");
PrintQueue(serviceQueue);
Console.WriteLine(" ");

AttendNext(serviceQueue);
AttendNext(serviceQueue);
Console.WriteLine(" ");

Console.WriteLine("Cola despues de atender 2 clientes:");
PrintQueue(serviceQueue);
Console.WriteLine(" ");

EnqueueVip(serviceQueue, "Cliente E");
Console.WriteLine("Llega Cliente E VIP. Cola actual:");
PrintQueue(serviceQueue);
Console.WriteLine(" ");

AttendAll(serviceQueue);
Console.WriteLine("Todos los clientes han sido atendidos.");
PrintQueue(serviceQueue);
Console.WriteLine(" ");

static void PrintQueue(Queue<string> queue)
{
    if(queue.Count == 0)
    {
        Console.WriteLine("[Cola vacía]");
        return;
    }
    Console.Write(" Frente -> [ ");
    foreach(string customer in queue)
    {
        Console.Write($"{customer}, ");
    }
    Console.Write("]");
    Console.WriteLine("");
}

static void AttendNext(Queue<string> queue)
{
    if(queue.Count == 0)
    {
        Console.WriteLine("No hay clientes en espera.");
        return;
    }
    string customer = queue.Dequeue();
    Console.WriteLine($"Atendiendo a: {customer} | clientes en espera: {queue.Count}");
}

static void AttendAll(Queue<string> queue)
{
    while (queue.Count != 0)
    {
        AttendNext(queue);
    }
}

static void EnqueueVip(Queue<string> queue, string customer)
{
    Queue<string> aux = new Queue<string>();

    while(queue.Count != 0)
    {
        aux.Enqueue(queue.Dequeue());
    }
    queue.Enqueue(customer);
    while(aux.Count != 0)
    {
        queue.Enqueue(aux.Dequeue());
    }
}