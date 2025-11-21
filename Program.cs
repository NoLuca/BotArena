using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Arena arena = new Arena(10);

        Bot bot1 = new Bot("Bot1", '1', 0, 0, ConsoleKey.W, ConsoleKey.S, ConsoleKey.A, ConsoleKey.D, ConsoleKey.F);
        Bot bot2 = new Bot("Bot2", '2', arena.Size - 1, arena.Size - 1, ConsoleKey.UpArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.RightArrow, ConsoleKey.Enter);

        arena.AddBot(bot1);
        arena.AddBot(bot2);

        Thread t1 = new Thread(() => bot1.Control(arena, bot2));
        Thread t2 = new Thread(() => bot2.Control(arena, bot1));

        t1.Start();
        t2.Start();

        // Loop principale per disegnare l'arena
        while (!arena.GameOver)
        {
            lock (arena.LockObj)
            {
                Console.Clear();
                arena.Draw();
            }
            Thread.Sleep(100);
        }

        Console.WriteLine("Gioco finito!");
    }
}