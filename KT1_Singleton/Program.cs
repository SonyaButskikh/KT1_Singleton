using System;
using System.Threading;

namespace KT1_Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread[] threads = new Thread[5];

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(AccessSingleton);
                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            Console.WriteLine("Работа завершена.");
            Console.ReadLine();
        }

        static void AccessSingleton()
        {
            Singleton singleton = Singleton.Instance;
            int count = singleton.IncrementAndGetCount();

            Console.WriteLine(
                $"Поток {Thread.CurrentThread.ManagedThreadId}: количество обращений = {count}"
            );
        }
    }
}
