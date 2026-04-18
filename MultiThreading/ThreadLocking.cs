using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
     class ThreadLocking
    {
        public void Display()
        {
            lock (this)
            {
                Console.WriteLine("[C# is an ");
                Thread.Sleep(5000);
                // Sleep for 5000 milliseconds
                Console.WriteLine("Object Oriented Programming Language]");
            }
        }
        static void Main()
        {
            ThreadLocking obj= new ThreadLocking();
            Thread t1= new Thread(obj.Display);
            Thread t2 = new Thread(obj.Display);
            Thread t3 = new Thread(obj.Display);
            t1.Start();
            t2.Start();
            t3.Start();
        }
    }
}
