class Bot
{
    public string Name { get; }
    public char Symbol { get; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int HP { get; private set; } = 10;

    private ConsoleKey Up, Down, Left, Right, Attack;

    public Bot(string name, char symbol, int startX, int startY, ConsoleKey up, ConsoleKey down, ConsoleKey left, ConsoleKey right, ConsoleKey attack)
    {
        Name = name;
        Symbol = symbol;
        X = startX;
        Y = startY;
        Up = up; Down = down; Left = left; Right = right; Attack = attack;
    }

    public void Control(Arena arena, Bot opponent)
    {
        while (!arena.GameOver)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                lock (arena.LockObj)
                {
                    // Movimento
                    if (key == Up && Y > 0) Y--;
                    else if (key == Down && Y < arena.Size - 1) Y++;
                    else if (key == Left && X > 0) X--;
                    else if (key == Right && X < arena.Size - 1) X++;
                    
                    // Attacco
                    else if (key == Attack)
                    {
                        if (Math.Abs(X - opponent.X) <= 1 && Math.Abs(Y - opponent.Y) <= 1)
                        {
                            opponent.HP--;
                            if (opponent.HP <= 0) arena.GameOver = true;
                        }
                    }
                }
            }
            Thread.Sleep(50);
        }
    }
}