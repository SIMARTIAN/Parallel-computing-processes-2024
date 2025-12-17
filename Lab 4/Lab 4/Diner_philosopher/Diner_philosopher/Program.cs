using System;
using System.Threading.Tasks;

namespace Diner_philosopher
{
    class Philosopher
    {
        private int id;
        private int leftFork;
        private int rightFork;
        private Semaphore[] forks;
        private Semaphore waiter;

        public Philosopher(int id, Semaphore[] forks, Semaphore waiter)
        {
            this.id = id;
            this.forks = forks;
            this.waiter = waiter;
            this.leftFork = id;
            this.rightFork = (id + 1) % forks.Length;
        }

        public void Run()
        {
            Random rand = new Random();
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Philosopher {id + 1} thinking {i} time");

                // Чекаємо дозволу від офіціанта
                waiter.WaitOne();

                // Беремо виделки
                forks[leftFork].WaitOne();
                Console.WriteLine($"Philosopher {id + 1} took left fork");
                forks[rightFork].WaitOne();
                Console.WriteLine($"Philosopher {id + 1} took right fork");

                // Їмо
                Console.WriteLine($"Philosopher {id + 1} eating {i} time");
                Thread.Sleep(rand.Next(50, 200));

                // Кладемо виделки
                forks[rightFork].Release();
                Console.WriteLine($"Philosopher {id + 1} put right fork");
                forks[leftFork].Release();
                Console.WriteLine($"Philosopher {id + 1} put left fork");

                // Відпускаємо офіціанта
                waiter.Release();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int forksCount = 5;
            int philosophersCount = 5;

            // Створюємо виделки
            Semaphore[] forks = new Semaphore[forksCount];
            for (int i = 0; i < forksCount; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }

            // Створюємо офіціанта 
            Semaphore waiter = new Semaphore(philosophersCount - 1, philosophersCount - 1);

            // Створюємо філософів і потоки
            Philosopher[] philosophersArray = new Philosopher[philosophersCount];
            Thread[] threads = new Thread[philosophersCount];

            for (int i = 0; i < philosophersCount; i++)
            {
                philosophersArray[i] = new Philosopher(i, forks, waiter);
                threads[i] = new Thread(philosophersArray[i].Run);
                threads[i].Start();
            }

            // Чекаємо на завершення всіх потоків
            foreach (var t in threads)
            {
                t.Join();
            }

            Console.WriteLine("Dinner finished.");
        }
    }
}
    