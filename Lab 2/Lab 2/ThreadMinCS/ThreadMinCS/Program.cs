using System.Threading.Tasks;

namespace TreadMinCS
{
    public class Program
    {
        private static readonly int dim = 10000000;    // розмір масиву
        private const int threadsCount = 4;              // кількість потоків 
        private Thread[] threads = new Thread[threadsCount];
        private readonly int[] arr = new int[dim];

        private int minIndex;
        private int minValue = int.MaxValue;

        // Локери для синхронізації
        private readonly object lockerForMin = new object();
        private readonly object lockerForCount = new object();

        private int finishedThreads = 0;

        static void Main(string[] args)
        {
            Program p = new Program();
            p.InitArr();
            Console.WriteLine("Array initialized.");

            p.RunParallelThreads();

            Console.WriteLine($"Min value: arr[{p.minIndex}] = {p.minValue}");
            Console.ReadKey();
        }

        // Ініціалізація масиву
        private void InitArr()
        {
            Random rnd = new Random();
            for (int i = 0; i < dim; i++)
                arr[i] = rnd.Next(1, 10000000);

            // вставляємо одне від’ємне значення
            int negIndex = rnd.Next(dim);
            arr[negIndex] = rnd.Next(-10000000, -1);
        }

        // Запуск потоків
        private void RunParallelThreads()
        {
            int partSize = dim / threadsCount;

            for (int i = 0; i < threadsCount; i++)
            {
                int start = i * partSize;
                int end = (i == threadsCount - 1) ? dim : (i + 1) * partSize;

                threads[i] = new Thread(() => FindMin(start, end));
                threads[i].Start();
            }

            // чекаємо завершення всіх потоків через Monitor.Wait/Monitor.Pulse
            lock (lockerForCount)
            {
                while (finishedThreads < threadsCount)
                    Monitor.Wait(lockerForCount);
            }
        }

        // Пошук мінімуму в частині масиву
        private void FindMin(int start, int end)
        {
            int localMin = int.MaxValue;
            int localIndex = -1;

            for (int i = start; i < end; i++)
            {
                if (arr[i] < localMin)
                {
                    localMin = arr[i];
                    localIndex = i;
                }
            }

            // синхронізований запис у глобальний мінімум
            lock (lockerForMin)
            {
                if (localMin < minValue)
                {
                    minValue = localMin;
                    minIndex = localIndex;
                }
            }

            // повідомляємо, що потік завершився
            lock (lockerForCount)
            {
                finishedThreads++;
                Monitor.Pulse(lockerForCount);
            }
        }
    }
}