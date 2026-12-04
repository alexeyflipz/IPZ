using UnityEngine;
using System.Collections.Generic;


public class GameManager
{
    private static GameManager instance;

    private GameManager() { }

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
                instance = new GameManager();

            return instance;
        }
    }

    public int score;

    public void AddScore(int value)
    {
        score += value;
    }
}

public class PlayerScore
{
    public void AddPoints()
    {
        GameManager.Instance.AddScore(10);
    }
}

public class EnemyScore
{
    public void AddPoints()
    {
        GameManager.Instance.AddScore(20);
    }
}

public interface ISubscriber
{
    void UpdateUI();
}

public class EventManager
{
    private List<ISubscriber> subscribers =
        new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        subscribers.Add(subscriber);
    }

    public void Notify()
    {
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.UpdateUI();
        }
    }
}

public class GameUI : ISubscriber
{
    public void UpdateUI()
    {
        Debug.Log("UI updated: item collected");
    }
}

public class GameLogger : ISubscriber
{
    public void UpdateUI()
    {
        Debug.Log("Log: player collected an item");
    }
}

// Without pattern
public class DirectInteraction
{
    public void CollectItem()
    {
        GameUI ui = new GameUI();
        GameLogger logger = new GameLogger();

        ui.UpdateUI();
        logger.UpdateUI();
    }
}

public class Lab9_Patterns : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== Singleton ===");

        GameManager.Instance.score = 0;

        PlayerScore player = new PlayerScore();
        EnemyScore enemy = new EnemyScore();

        player.AddPoints();
        enemy.AddPoints();

        Debug.Log("Total score: " +
                  GameManager.Instance.score);

        Debug.Log("Same instance: " +
            object.ReferenceEquals(
                GameManager.Instance,
                GameManager.Instance));

        Debug.Log("=== Observer ===");

        EventManager events = new EventManager();

        events.Subscribe(new GameUI());
        events.Subscribe(new GameLogger());

        Debug.Log("Player collected an item");
        events.Notify();

        Debug.Log("=== Without pattern ===");

        DirectInteraction direct = new DirectInteraction();
        direct.CollectItem();
    }
}