using UnityEngine;
using UnityEngine.InputSystem;

public class AudioSystem
{
    public void PlayMusic()
    {
        Debug.Log("Playing background music...");
    }

    public void StopMusic()
    {
        Debug.Log("Stopping music...");
    }
}

public class SaveSystem
{
    public void SaveGame()
    {
        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        Debug.Log("Game loaded!");
    }
}

public class UISystem
{
    public void ShowMainMenu()
    {
        Debug.Log("Main Menu displayed");
    }
}

public class GameFacade
{
    private AudioSystem audio = new AudioSystem();
    private SaveSystem save = new SaveSystem();
    private UISystem ui = new UISystem();

    public void StartGame()
    {
        audio.PlayMusic();
        ui.ShowMainMenu();
        save.LoadGame();

        Debug.Log("Game started through Facade");
    }

    public void ExitGame()
    {
        save.SaveGame();
        audio.StopMusic();

        Debug.Log("Game exited through Facade");
    }
}

public class Lab19_Facade : MonoBehaviour
{
    private GameFacade game = new GameFacade();

    void Start()
    {
        game.StartGame();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            game.ExitGame();
        }
    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(20, 20, 200, 40),
            "Start Game"))
        {
            game.StartGame();
        }

        if (GUI.Button(new Rect(20, 70, 200, 40),
            "Exit Game"))
        {
            game.ExitGame();
        }
    }
}