class Arena
{
    public int Size { get; }
    public object LockObj { get; } = new object();
    public bool GameOver { get; set; } = false;

    private Bot[] bots = new Bot[2];
    private int botCount = 0;

    public Arena(int size)
    {
        Size = size;
    }

    public void AddBot(Bot bot)
    {
        if (botCount < 2)
        {
            bots[botCount++] = bot;
        }
    }

    public void Draw()
    {
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                char c = '.';
                foreach (var bot in bots)
                {
                    if (bot.X == x && bot.Y == y) c = bot.Symbol;
                }
                Console.Write(c);
            }
            Console.WriteLine();
        }

        foreach (var bot in bots)
        {
            Console.WriteLine($"{bot.Name} HP: {bot.HP}");
        }
    }
}