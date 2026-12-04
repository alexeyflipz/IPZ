using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attack = 30;
    public int health = 100;
    public float speed = 3.5f;
    public int playerArmor = 5;

    void Start()
    {
        int damage = attack - playerArmor;

        Debug.Log("Enemy: " + enemyName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Enemy " + enemyName +
                  " deals " + damage + " damage");
    }
}