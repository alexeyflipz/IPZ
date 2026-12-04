using UnityEngine;
using System;
using System.Collections.Generic;

// Singleton + Observer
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

    public event Action OnGameStarted;

    public void StartGame()
    {
        Debug.Log("Game started!");
        OnGameStarted?.Invoke();
    }
}

// Factory
public class EnemyFactory
{
    public GameObject CreateEnemy(Vector3 position)
    {
        GameObject enemy =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        enemy.name = "Enemy";
        enemy.transform.position = position;

        Debug.Log("Factory: Enemy created");

        return enemy;
    }
}

// State
public interface IEnemyState
{
    void Execute();
}

public class PatrolState : IEnemyState
{
    public void Execute()
    {
        Debug.Log("Enemy is patrolling");
    }
}

public class AttackState : IEnemyState
{
    public void Execute()
    {
        Debug.Log("Enemy is attacking");
    }
}

public class Enemy
{
    private IEnemyState state;

    public void SetState(IEnemyState newState)
    {
        state = newState;
        state.Execute();
    }
}

// Command
public interface ICommand
{
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private Transform target;
    private Vector3 previousPosition;

    public MoveCommand(Transform target)
    {
        this.target = target;
    }

    public void Execute()
    {
        previousPosition = target.position;
        target.position += Vector3.right;

        Debug.Log("Player moved: " + target.position);
    }

    public void Undo()
    {
        target.position = previousPosition;

        Debug.Log("Movement undone: " + target.position);
    }
}

public class CommandInvoker
{
    private Stack<ICommand> history =
        new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void Undo()
    {
        if (history.Count > 0)
            history.Pop().Undo();
        else
            Debug.Log("History is empty");
    }

    public int Count => history.Count;
}

// Facade
public class GameFacade
{
    private EnemyFactory factory = new EnemyFactory();
    private CommandInvoker invoker = new CommandInvoker();

    private List<Enemy> enemies = new List<Enemy>();

    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }

    public void SpawnEnemy()
    {
        factory.CreateEnemy(new Vector3(
            -3f + enemies.Count * 2f, 1f, 3f));

        Enemy enemy = new Enemy();
        enemy.SetState(new PatrolState());

        enemies.Add(enemy);
    }

    public void Attack()
    {
        foreach (Enemy enemy in enemies)
            enemy.SetState(new AttackState());
    }

    public void Patrol()
    {
        foreach (Enemy enemy in enemies)
            enemy.SetState(new PatrolState());
    }

    public void MovePlayer(Transform player)
    {
        invoker.ExecuteCommand(new MoveCommand(player));
    }

    public void UndoLastAction()
    {
        invoker.Undo();
    }

    public int EnemyCount => enemies.Count;
    public int HistoryCount => invoker.Count;
}

// Main controller
public class Lab21_GameArchitecture : MonoBehaviour
{
    private GameFacade game = new GameFacade();

    private bool started = false;

    void Start()
    {
        GameManager.Instance.OnGameStarted += ShowMessage;
    }

    void ShowMessage()
    {
        started = true;
        Debug.Log("Observer: UI updated. Game started!");
    }

    void OnDestroy()
    {
        GameManager.Instance.OnGameStarted -= ShowMessage;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 10, 300, 30),
            "Enemies: " + game.EnemyCount);

        GUI.Label(new Rect(20, 35, 300, 30),
            "Command history: " + game.HistoryCount);

        if (GUI.Button(new Rect(20, 70, 200, 35),
            "Start Game"))
            game.StartGame();

        GUI.enabled = started;

        if (GUI.Button(new Rect(20, 115, 200, 35),
            "Spawn Enemy"))
            game.SpawnEnemy();

        if (GUI.Button(new Rect(20, 160, 200, 35),
            "Attack State"))
            game.Attack();

        if (GUI.Button(new Rect(20, 205, 200, 35),
            "Patrol State"))
            game.Patrol();

        if (GUI.Button(new Rect(20, 250, 200, 35),
            "Move Player"))
            game.MovePlayer(transform);

        if (GUI.Button(new Rect(20, 295, 200, 35),
            "Undo Last Action"))
            game.UndoLastAction();

        GUI.enabled = true;
    }
}