using UnityEngine;
using UnityEngine.InputSystem;

public interface IState
{
    void Enter();
    void Update();
    void Exit();
}

public class IdleState : IState
{
    public void Enter()
    {
        Debug.Log("Enter Idle");
    }

    public void Update()
    {
        Debug.Log("Waiting...");
    }

    public void Exit()
    {
        Debug.Log("Exit Idle");
    }
}

public class RunState : IState
{
    public void Enter()
    {
        Debug.Log("Start Running");
    }

    public void Update()
    {
        Debug.Log("Running forward");
    }

    public void Exit()
    {
        Debug.Log("Stop Running");
    }
}

public class JumpState : IState
{
    public void Enter()
    {
        Debug.Log("Enter Jump");
    }

    public void Update()
    {
        Debug.Log("Player is jumping");
    }

    public void Exit()
    {
        Debug.Log("Exit Jump");
    }
}

public class Player
{
    private IState currentState;

    public string StateName
    {
        get
        {
            return currentState?.GetType().Name;
        }
    }

    public void SetState(IState newState)
    {
        currentState?.Exit();

        currentState = newState;

        currentState.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }
}

public class Lab14_State : MonoBehaviour
{
    private Player player;

    void Start()
    {
        player = new Player();
        player.SetState(new IdleState());
        player.Update();
    }

    void ChangeState(IState state)
    {
        player.SetState(state);
        player.Update();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            ChangeState(new IdleState());

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            ChangeState(new RunState());

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            ChangeState(new JumpState());
    }

    void OnGUI()
    {
        if (player == null)
            return;

        GUI.Label(new Rect(20, 20, 300, 30),
            "Current state: " + player.StateName);

        if (GUI.Button(new Rect(20, 60, 200, 40),
            "Idle (1)"))
        {
            ChangeState(new IdleState());
        }

        if (GUI.Button(new Rect(20, 110, 200, 40),
            "Run (2)"))
        {
            ChangeState(new RunState());
        }

        if (GUI.Button(new Rect(20, 160, 200, 40),
            "Jump (3)"))
        {
            ChangeState(new JumpState());
        }
    }
}