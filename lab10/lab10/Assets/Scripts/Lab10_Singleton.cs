using UnityEngine;
using UnityEngine.SceneManagement;

public class Lab10_Singleton : MonoBehaviour
{
    public static Lab10_Singleton Instance { get; private set; }

    public int Score { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate GameManager destroyed");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("GameManager initialized");
    }

    public void AddScore(int value)
    {
        Score += value;
        Debug.Log("Score: " + Score);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 250, 30),
                  "Score: " + Score);

        if (GUI.Button(new Rect(20, 60, 200, 40),
                       "Add 10 points"))
        {
            AddScore(10);
        }

        if (GUI.Button(new Rect(20, 110, 200, 40),
                       "Add 20 points"))
        {
            AddScore(20);
        }

        if (GUI.Button(new Rect(20, 160, 200, 40),
                       "Reload scene"))
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }
    }
}