using UnityEngine;
using UnityEngine.InputSystem;

public interface IInputController
{
    Vector3 GetMovement();
}

public class OldInputSystem
{
    public float GetHorizontal()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null)
            return 0;

        if (keyboard.aKey.isPressed)
            return -1;

        if (keyboard.dKey.isPressed)
            return 1;

        return 0;
    }

    public float GetVertical()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null)
            return 0;

        if (keyboard.wKey.isPressed)
            return 1;

        if (keyboard.sKey.isPressed)
            return -1;

        return 0;
    }
}

public class InputAdapter : IInputController
{
    private OldInputSystem oldInput = new OldInputSystem();

    public Vector3 GetMovement()
    {
        return new Vector3(
            oldInput.GetHorizontal(),
            0,
            oldInput.GetVertical()
        );
    }
}

public class NewInputController : IInputController
{
    public Vector3 GetMovement()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null)
            return Vector3.zero;

        Vector3 direction = Vector3.zero;

        if (keyboard.leftArrowKey.isPressed)
            direction.x -= 1;

        if (keyboard.rightArrowKey.isPressed)
            direction.x += 1;

        if (keyboard.upArrowKey.isPressed)
            direction.z += 1;

        if (keyboard.downArrowKey.isPressed)
            direction.z -= 1;

        return direction;
    }
}

public class Player
{
    private IInputController input;

    public void SetInput(IInputController controller)
    {
        input = controller;
    }

    public void Move(Transform target, float speed)
    {
        Vector3 direction = input.GetMovement();

        target.position +=
            direction.normalized * speed * Time.deltaTime;
    }
}

public class Lab17_Adapter : MonoBehaviour
{
    public float speed = 3f;

    private Player player;
    private string currentInput = "Old Input (WASD)";

    void Start()
    {
        player = new Player();
        player.SetInput(new InputAdapter());

        Debug.Log("Old input connected through adapter");
    }

    void Update()
    {
        player.Move(transform, speed);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 350, 30),
            "Current input: " + currentInput);

        GUI.Label(new Rect(20, 45, 350, 30),
            "Position: " + transform.position);

        if (GUI.Button(new Rect(20, 80, 220, 40),
            "Old Input (WASD)"))
        {
            player.SetInput(new InputAdapter());
            currentInput = "Old Input (WASD)";

            Debug.Log("Old input connected through adapter");
        }

        if (GUI.Button(new Rect(20, 130, 220, 40),
            "New Input (Arrows)"))
        {
            player.SetInput(new NewInputController());
            currentInput = "New Input (Arrows)";

            Debug.Log("New input connected");
        }
    }
}