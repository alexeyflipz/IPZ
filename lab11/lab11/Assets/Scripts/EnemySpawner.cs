using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    private Dictionary<string, GameObject> enemies =
        new Dictionary<string, GameObject>();

    private int spawnCount = 0;

    void Start()
    {
        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab != null)
            {
                enemies[prefab.name] = prefab;
                Debug.Log("Registered enemy: " + prefab.name);
            }
        }
    }

    public GameObject CreateEnemy(string type)
    {
        if (!enemies.ContainsKey(type))
        {
            Debug.LogWarning("Unknown enemy: " + type);
            return null;
        }

        Vector3 position = new Vector3(
            -3f + (spawnCount % 4) * 2f,
            1f,
            (spawnCount / 4) * 2f
        );

        GameObject enemy = Instantiate(
            enemies[type],
            position,
            Quaternion.identity
        );

        spawnCount++;

        Debug.Log("Spawned enemy: " + type);

        return enemy;
    }

    void OnGUI()
    {
        int y = 20;

        foreach (string type in enemies.Keys)
        {
            if (GUI.Button(new Rect(20, y, 200, 40),
                           "Spawn " + type))
            {
                CreateEnemy(type);
            }

            y += 50;
        }
    }
}