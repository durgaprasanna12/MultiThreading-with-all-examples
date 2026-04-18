using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class ConstructorsUsingThread
    {
       /* static void test1()
        {
            for (int i = 0; i <= 100; i++)
            {
                Console.WriteLine("Test" + i);
            }

        }*/
        static void Test(object max)
        {
            int num= Convert.ToInt32(max);
            for (int i=1;i<=num; i++)
            {
                Console.WriteLine("Test" + i);
            }
        }


        static void Main()
        {
            //ThreadStart obj= new ThreadStart(test1);
            //ThreadStart obj = delegate() { Test(100); };
            //ThreadStart obj = () => Test(100);
            //ThreadStart obj = Test1;
            ParameterizedThreadStart obj = new ParameterizedThreadStart(Test);

            Thread t1 = new Thread(obj);

            t1.Start (50);
        }
    }
}
