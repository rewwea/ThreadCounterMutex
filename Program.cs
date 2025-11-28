using System;
using System.Threading;

namespace ThreadCounterMutex
{
    class Program
    {
        static int counter = 0;
        static Mutex mutex = new Mutex();

        static void Increment()
        {
            for (int i = 0; i < 5000; i++)
            {
                mutex.WaitOne();     // блокируем доступ
                counter++;           // увеличиваем счётчик
                mutex.ReleaseMutex(); // освобождаем доступ
            }
        }

        static void Main(string[] args)
        {
            Thread t1 = new Thread(Increment);
            Thread t2 = new Thread(Increment);

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("Итоговый счётчик: " + counter);
        }
    }
}