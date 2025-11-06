using System;
using System.Threading;

namespace MultithreadingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started");

            Thread t1 = new Thread(PrintNumbers);
            Thread t2 = new Thread(PrintAlphabets);

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("Main Thread Completed");
        }

        static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("[Thread 1] Number: " + i);
                Thread.Sleep(500);
            }
        }

        static void PrintAlphabets()
        {
            for (char ch = 'A'; ch <= 'E'; ch++)
            {
                Console.WriteLine("[Thread 2] Alphabet: " + ch);
                Thread.Sleep(500); 
            }
        }
    }
}
