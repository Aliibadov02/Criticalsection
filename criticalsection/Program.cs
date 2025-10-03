using System;
using System.Threading;

class Program
{
    #region DeadLock Nümunəsi
    static object obj1 = new object();
    static object obj2 = new object();
    static object obj3 = new object();

    static void Foo1()
    {
        lock (obj1)
        {
            Console.WriteLine("Objekt 1 kilidləndi");
            Thread.Sleep(1000);
            lock (obj2)
            {
                Console.WriteLine("Objekt 2 kilidləndi");
            }
        }
    }

    static void Foo2()
    {
        lock (obj2)
        {
            Console.WriteLine("Objekt 2 kilidləndi");
            Thread.Sleep(1000);
            lock (obj3)
            {
                Console.WriteLine("Objekt 3 kilidləndi");
            }
        }
    }

    static void Foo3()
    {
        lock (obj3)
        {
            Console.WriteLine("Objekt 3 kilidləndi");
            Thread.Sleep(1000);
            lock (obj1)
            {
                Console.WriteLine("Objekt 1 kilidləndi");
            }
        }
    }
    #endregion

    static void Main(string[] args)
    {
        Thread[] threads = new Thread[5];
        var sync = new object();

        #region Monitor Nümunəsi
        //Counter nümunəsi
        //for (int i = 0; i < 5; i++)
        //{
        //    threads[i] = new Thread(() =>
        //    {
        //        for (int j = 0; j < 1000000; j++)
        //        {
        //            Monitor.Enter(sync);
        //            try
        //            {
        //                Counter.Count++;
        //                if (Counter.Count % 2 == 0)
        //                    Counter.Count2++;
        //            }
        //            finally
        //            {
        //                Monitor.Exit(sync);
        //            }
        //        }
        //    });
        //}
        //for (int i = 0; i < 5; i++) threads[i].Start();
        //for (int i = 0; i < 5; i++) threads[i].Join();
        //Console.WriteLine($"Count: {Counter.Count}");
        //Console.WriteLine($"Count2: {Counter.Count2}");
        #endregion

        #region BankAccount Monitor Nümunəsi
        //Random rnd = new Random();
        //BankAccount account = new BankAccount();
        //for (int i = 0; i < 5; i++)
        //{
        //    threads[i] = new Thread(() =>
        //    {
        //        for (int j = 0; j < 1000; j++)
        //        {
        //            account.Deposit(10);
        //            int delay = rnd.Next(0, 5);
        //            Thread.Sleep(delay);
        //        }
        //    });
        //}
        //for (int i = 0; i < 5; i++) threads[i].Start();
        //for (int i = 0; i < 5; i++) threads[i].Join();
        //Console.WriteLine($"Son balans: {account.Balance}");
        #endregion

        #region DeadLock Nümunəsi Main
        //Thread t1 = new Thread(Foo1);
        //Thread t2 = new Thread(Foo2);
        //Thread t3 = new Thread(Foo3);
        //t1.Start();
        //t2.Start();
        //t3.Start();
        //t1.Join();
        //t2.Join();
        //t3.Join();
        #endregion
    }

    class Counter
    {
        public static int Count = 0;
        public static int Count2 = 0;
    }

    class BankAccount
    {
        public int Balance { get; private set; } = 0;

        public void Deposit(int amount)
        {
            Balance += amount;
        }

        public void Withdraw(int amount)
        {
            Balance -= amount;
        }
    }
}
