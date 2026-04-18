using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class Threadperformance
    {
        public static void IncrementCounter1()
        {
            long Count = 0;
            for(long i=0;i<1000000000; i++)
            
                Count += 1;
            
            Console.WriteLine("IncrementCounter1: " + Count);
        }
        public static void IncrementCounter2()
        {
            long Count = 0;
            for (long i = 0; i < 1000000000; i++)

                Count += 1;

            Console.WriteLine("IncrementCounter2: " + Count);
        }
        static void Main()
        {
            Thread t1= new Thread(IncrementCounter1);
            Thread t2 = new Thread(IncrementCounter2);

            Stopwatch s1= new Stopwatch();
            Stopwatch s2 = new Stopwatch();
            s1.Start();
            IncrementCounter1();
            IncrementCounter2();
             s1.Stop();
           

            s1.Start();
             t1.Start();
                t2.Start();
            s1.Stop();

            t1.Join();
            t2.Join();
            Console.WriteLine("Time taken to complete the work in single threaded model: " + s1.ElapsedMilliseconds + " milliseconds");
            Console.WriteLine("Time taken to complete the work in Multi threaded model: " + s2.ElapsedMilliseconds + " milliseconds");


        }

    }
}
