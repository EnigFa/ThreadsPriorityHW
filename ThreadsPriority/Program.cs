using System;
using System.Threading;



class Program
{
    static void PrintLow()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("Low");
            Thread.Sleep(100);
        }
    }

    static void PrintNormal()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("Normal");
            Thread.Sleep(100);
        }
    }

    static void PrintHigh()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine("High");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Console.WriteLine("=== Первинний запуск ===");

        Thread threadLow = new Thread(PrintLow);
        Thread threadNormal = new Thread(PrintNormal);
        Thread threadHigh = new Thread(PrintHigh);

        threadLow.Priority = ThreadPriority.Lowest;
        threadNormal.Priority = ThreadPriority.Normal;
        threadHigh.Priority = ThreadPriority.Highest;

        threadLow.Start();
        threadNormal.Start();
        threadHigh.Start();

        threadLow.Join();
        threadNormal.Join();
        threadHigh.Join();

        Console.WriteLine("\n=== Зміна пріоритетності ===");

        Thread threadLow2 = new Thread(PrintLow);
        Thread threadNormal2 = new Thread(PrintNormal);
        Thread threadHigh2 = new Thread(PrintHigh);

        threadLow2.Priority = ThreadPriority.Highest;
        threadNormal2.Priority = ThreadPriority.Normal;
        threadHigh2.Priority = ThreadPriority.Lowest;

        threadLow2.Start();
        threadNormal2.Start();
        threadHigh2.Start();

        threadLow2.Join();
        threadNormal2.Join();
        threadHigh2.Join();

        Console.WriteLine("\nГотово!");
    }
}
