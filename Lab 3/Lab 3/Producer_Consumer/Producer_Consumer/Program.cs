using System;
using System.Collections.Generic;
using System.Threading;

namespace Producer_ConsumerCS
{
    class Program
    {
        static readonly int BUFFER_SIZE = 10;       // місткість сховища
        static readonly int PRODUCERS_COUNT = 2;    // кількість виробників
        static readonly int CONSUMERS_COUNT = 3;    // кількість споживачів
        static readonly int ITEMS_PER_PRODUCER = 10; // скільки виробляє кожен виробник

        static Semaphore empty = new Semaphore(BUFFER_SIZE, BUFFER_SIZE);
        static Semaphore full = new Semaphore(0, BUFFER_SIZE);
        static Semaphore access = new Semaphore(1, 1);

        static Queue<string> storage = new Queue<string>();
        static int producedItems = 0;
        static readonly object countLock = new object();

        static void Main()
        {
            Thread[] producers = new Thread[PRODUCERS_COUNT];
            Thread[] consumers = new Thread[CONSUMERS_COUNT];

            // Старт продюсерів
            for (int i = 0; i < PRODUCERS_COUNT; i++)
            {
                int id = i;
                producers[i] = new Thread(() => ProducerWork(id));
                producers[i].Start();
            }

            // Старт споживачів
            for (int i = 0; i < CONSUMERS_COUNT; i++)
            {
                int id = i;
                consumers[i] = new Thread(() => ConsumerWork(id));
                consumers[i].Start();
            }

            foreach (var t in producers) t.Join();
            foreach (var t in consumers) t.Join();

            Console.WriteLine("All items produced and consumed.");
        }

        static void ProducerWork(int producerId)
        {
            Random rand = new Random();
            for (int i = 0; i < ITEMS_PER_PRODUCER; i++)
            {
                string item = $"item[{producerId}-{rand.Next(0, 100)}]";

                empty.WaitOne();   // чекаємо місце в буфері
                access.WaitOne();  // отримуємо доступ

                storage.Enqueue(item);
                Console.WriteLine($"Producer {producerId} produced {item}");

                access.Release();
                full.Release();    // сигналізуємо про наявність елемента

                lock (countLock)
                {
                    producedItems++;
                }

                Thread.Sleep(rand.Next(50, 200));
            }
        }

        static void ConsumerWork(int consumerId)
        {
            while (true)
            {
                // Перевіряємо, чи всі елементи вироблені та буфер порожній
                lock (countLock)
                {
                    if (producedItems >= PRODUCERS_COUNT * ITEMS_PER_PRODUCER && storage.Count == 0)
                        break;
                }

                full.WaitOne();    // чекаємо елемент
                access.WaitOne();  // отримуємо доступ

                if (storage.Count > 0)
                {
                    string item = storage.Dequeue();
                    Console.WriteLine($"\tConsumer {consumerId} consumed {item}");
                }

                access.Release();
                empty.Release();   // сигналізуємо про вільне місце

                Thread.Sleep(100);
            }
        }
    }
}
