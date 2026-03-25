
using App.Classes;

internal class Program
{
    static void Main()
    {
        SimpleQueue queue = new SimpleQueue();

        queue.Enqueue("Knight");
        queue.Enqueue("Mage");
        queue.Enqueue("Archer");

        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
    }
}

// REFLECTION QUESTIONS
//
// 1) FIFO stands for First In, First Out. 
// 2) Any sort of perishable product stocking uses a queue so that each product can get used before it expires, 
//    as well as anything where people have to wait in line for service
// 3) At least in my implementation, shifting the queue involves copying over every value in the queue, which could take 
//    a lot of time in a bigger queue