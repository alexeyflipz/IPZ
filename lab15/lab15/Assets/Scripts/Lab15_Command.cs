using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private Transform target;
    private Vector3 direction;
    private Vector3 previousPosition;

    public MoveCommand(Transform target, Vector3 direction)
    {
        this.target = target;
        this.direction = direction;
    }

    public void Execute()
    {
        previousPosition = target.position;
        target.position += direction;

        Debug.Log("Move: " + target.position);
    }

    public void Undo()
    {
        target.position = previousPosition;

        Debug.Log("Undo: " + target.position);
    }
}

public class CommandInvoker
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public int Count => history.Count;

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);

        Debug.Log("History count: " + history.Count);
    }

    public void UndoLast()
    {
        if (history.Count > 0)
        {
            history.Pop().Undo();
            Debug.Log("History count: " + history.Count);
        }
        else
        {
            Debug.Log("History is empty");
        }
    }

    public void ClearHistory()
    {
        history.Clear();
        Debug.Log("History cleared");
    }
}

public class Lab15_Command : MonoBehaviour
{
    private CommandInvoker invoker = new CommandInvoker();

    void Move(Vector3 direction)
    {
        invoker.ExecuteCommand(
            new MoveCommand(transform, direction)
        );
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.wasPressedThisFrame)
            Move(Vector3.forward);

        if (Keyboard.current.sKey.wasPressedThisFrame)
            Move(Vector3.back);

        if (Keyboard.current.aKey.wasPressedThisFrame)
            Move(Vector3.left);

        if (Keyboard.current.dKey.wasPressedThisFrame)
            Move(Vector3.right);

        if (Keyboard.current.zKey.wasPressedThisFrame)
            invoker.UndoLast();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 10, 300, 30),
            "History: " + invoker.Count);

        GUI.Label(new Rect(20, 35, 300, 30),
            "Position: " + transform.position);

        if (GUI.Button(new Rect(20, 70, 150, 35),
            "Forward (W)"))
            Move(Vector3.forward);

        if (GUI.Button(new Rect(20, 115, 150, 35),
            "Backward (S)"))
            Move(Vector3.back);

        if (GUI.Button(new Rect(20, 160, 150, 35),
            "Left (A)"))
            Move(Vector3.left);

        if (GUI.Button(new Rect(180, 160, 150, 35),
            "Right (D)"))
            Move(Vector3.right);

        if (GUI.Button(new Rect(20, 205, 150, 35),
            "Undo (Z)"))
            invoker.UndoLast();

        if (GUI.Button(new Rect(180, 205, 150, 35),
            "Clear History"))
            invoker.ClearHistory();
    }
}