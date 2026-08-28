using System;
using System.Threading;
using static System.Console;

public class TestThread
{
    static void PrintNumber()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Thread : {i}");
        }
    }

    static void Work()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"작업 : {i}");
            Thread.Sleep(500);
        }
    }

    static int count = 0;

    static readonly object lockobject = new object();

    static void Add()
    {
        for (int i = 0; i < 1000000; i++)
        {
            //lock (lockobject)
            //{
            //    count++;

            //    //Console.WriteLine("Thread => " + count);
            //}

            //count++;

            // Increment : 단순 증가용 Lock
            Interlocked.Increment(ref count);

            // Decremnet : 단순 감소용 Lock
            //Interlocked.Decrement(ref count);
        }
    }


    static void Main()
    {
        //Thread thread = new Thread( PrintNumber );

        //thread.Start();

        //for (int i = 1; i <= 5; i++)
        //{
        //    Console.WriteLine($"Main Thread : {i}");

        //    // Sleep : 일정 시간 동안 Thread 를 멈추고 싶을 때. 1000ms
        //    Thread.Sleep(1000);
        //}

        //Thread thread = new Thread(Work);

        //Thread thread_Lambda = new Thread(() =>
        //{
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        Console.WriteLine($"Thread_Lambda : {i}");
        //    }
        //});


        //thread.Start();

        //thread_Lambda.Start();

        //// Join : Thread 가 끝날 때까지 대기
        //thread_Lambda.Join();


        //WriteLine("모든 작업 완료");

        //Thread thread1 = new Thread(() =>
        //{
        //    for (int i = 0; i < 10000; i++)
        //    {
        //        count++;

        //        Console.WriteLine("Thread1 => " + count);
        //    }
        //});

        //Thread thread2 = new Thread(() =>
        //{
        //    for (int i = 0; i < 10000; i++)
        //    {
        //        count++;

        //        Console.WriteLine("Thread2 => " + count);
        //    }
        //});

        Thread thread1 = new Thread(Add);
        Thread thread2 = new Thread(Add);

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        WriteLine(count);
    }
}