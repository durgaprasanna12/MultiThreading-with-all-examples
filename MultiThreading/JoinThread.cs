using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class JoinThread
    {
        static void Test1()
        {
            Console.WriteLine("Thread1 is starting.. ");
            for (int i = 0; i <= 50; i++)                Console.WriteLine("test1  " + i);
                Thread.Sleep(5000); // Sleep for 100 milliseconds
                Console.WriteLine("Thread1 is Exiting.. ");
            
        }
        static void Test2()
        {
            Console.WriteLine("Thread2 is starting.. ");
            for (int i = 0; i <= 50; i++)
            {
                Console.WriteLine("test2  " + i);
            }
            Console.WriteLine("Thread2 is exiting.. ");
        }
        static void Test3()
        {
            Console.WriteLine("Thread3 is starting.. ");
            for (int i = 0; i <= 50; i++)
            {
                Console.WriteLine("test3  " + i);
            }
            Console.WriteLine("Thread3 is exiting.. ");
        }
        static void Main()
        {
            Console.WriteLine("Main Thread is Starting... ");
            Thread t1 = new Thread(Test1);
            Thread t2 = new Thread(Test2);
            Thread t3 = new Thread(Test3);
            t1.Start();
            t2.Start();
            t3.Start();
            t1.Join(3000); //Main thread waits for 3 seconds for t1 to complete and then continues with the execution of the main thread. If t1 completes before 3 seconds, the main thread will continue immediately after t1 finishes.
            t2.Join();
            t3.Join();
            Console.WriteLine("Main Thread is exiting");
        }
    }
}
