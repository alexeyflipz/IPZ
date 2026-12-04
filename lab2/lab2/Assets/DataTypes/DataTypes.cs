using UnityEngine;

public class DataTypes : MonoBehaviour
{
    public int health = 100;
    public float speed = 5.5f;
    public string playerName = "Hero";
    public bool isAlive = true;

    public int a = 20;
    public int b = 10;

    void Start()
    {
        Debug.Log("Player: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Is alive: " + isAlive);

        Debug.Log("Sum: " + (a + b));
        Debug.Log("Difference: " + (a - b));
        Debug.Log("Product: " + (a * b));

        Debug.Log("Health > 0: " + (health > 0));
        Debug.Log("Player name: " + playerName);
    }
}