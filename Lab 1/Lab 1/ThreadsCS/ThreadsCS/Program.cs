using System.Globalization;
using System.Threading.Tasks;
using System;
using System.Threading;


namespace ThreadsCS
{
    
    public class Program
    {
        private static bool canStop = false; 

        static void Main(string[] args)
        {
            Start();
        }

        static void Start()
        {
            int threadCount = 5; 
            Thread[] threads = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int threadIndex = i; 
                threads[i] = new Thread(() => Calculator(threadIndex + 1));
                threads[i].Start();
            }

          
            Thread stopper = new Thread(Stopper);
            stopper.Start();
        }

        static void Calculator(int id)
        {
            long sum = 0;
            int count = 0;
            int step = id; 

            while (!canStop)
            {
                sum += count * step;
                count++;
                Thread.Sleep(1); 
            }

            Console.WriteLine($"Потік {id}: сума = {sum}, к-сть = {count}");
        }

        static void Stopper()
        {
            Thread.Sleep(1000); 
            canStop = true;
        }
    }
}