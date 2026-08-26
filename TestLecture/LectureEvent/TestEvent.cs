using System;

public class TestEvent
{
    static int count;

    static PlayerClass player;

    static void Main(string[] args)
    {
        player = new PlayerClass();
        player.StartGame();

        count = player.GameCount;        

        player.OnDead += ShowGameOver;
        player.OnDead += ContinueGame;

        player.OnCount += OnGameCount;

        while(count >= 0)
        {
            player.Die();
        }        
    }

    static void ShowGameOver()
    {
        Console.WriteLine("\nGame Over\n");
    }

    static void ContinueGame()
    {
        Console.Write("\n다시 하시겠습니까? ");
        string ans = Console.ReadLine();
    }

    static void ResetGame()
    {
        Console.Write("\n게임이 완전히 종료됐습니다.");
    }

    static void OnGameCount(int inCount)
    {
        count = inCount;

        if( count == 0 )
        {
            player.OnDead -= ContinueGame;
            player.OnDead += ResetGame;
        }
    }
}

public class PlayerClass
{
    int m_count;

    public event Action? OnDead;

    public event Action<int>? OnCount;

    public int GameCount => m_count;

    public void StartGame()
    {
        m_count = 3;
    }

    public void Die()
    {
        m_count--;

        OnCount?.Invoke(m_count);

        Console.WriteLine("\nPlayer 사망! 남은 기회 ( {0} ) \n",  m_count);

        OnDead?.Invoke();
    }
}