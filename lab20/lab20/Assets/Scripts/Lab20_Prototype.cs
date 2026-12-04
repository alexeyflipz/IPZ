using UnityEngine;
using System.Collections.Generic;

public abstract class EnemyPrototype
{
    public string Name;
    public int Health;

    public abstract EnemyPrototype Clone();
}

public class Goblin : EnemyPrototype
{
    public Goblin()
    {
        Name = "Goblin";
        Health = 100;
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Troll : EnemyPrototype
{
    public Troll()
    {
        Name = "Troll";
        Health = 200;
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Orc : EnemyPrototype
{
    public Orc()
    {
        Name = "Orc";
        Health = 150;
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Lab20_Prototype : MonoBehaviour
{
    public GameObject goblinPrefab;
    public GameObject trollPrefab;
    public GameObject orcPrefab;

    private int spawnCount = 0;

    void Start()
    {
        List<EnemyPrototype> prototypes =
            new List<EnemyPrototype>()
        {
            new Goblin(),
            new Troll(),
            new Orc()
        };

        List<EnemyPrototype> army =
            new List<EnemyPrototype>();

        foreach (EnemyPrototype prototype in prototypes)
        {
            for (int i = 0; i < 2; i++)
            {
                EnemyPrototype clone = prototype.Clone();

                army.Add(clone);

                Debug.Log("Created clone: " +
                    clone.Name + " HP=" + clone.Health);
            }
        }

        Debug.Log("Army size: " + army.Count);

        EnemyPrototype modified = prototypes[0].Clone();
        modified.Health = 250;

        Debug.Log("Original HP: " + prototypes[0].Health);
        Debug.Log("Modified clone HP: " + modified.Health);
    }

    void SpawnClone(GameObject prefab)
    {
        if (prefab == null)
            return;

        Vector3 position = new Vector3(
            -3f + (spawnCount % 4) * 2f,
            1f,
            (spawnCount / 4) * 2f
        );

        GameObject clone = Instantiate(
            prefab, position, Quaternion.identity);

        float scale = Random.Range(0.7f, 1.4f);

        clone.transform.localScale *= scale;

        spawnCount++;

        Debug.Log("Spawned clone: " + prefab.name +
            " | Scale: " + scale.ToString("F2"));
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 10, 250, 30),
            "Clones created: " + spawnCount);

        if (GUI.Button(new Rect(20, 50, 200, 40),
            "Clone Goblin"))
        {
            SpawnClone(goblinPrefab);
        }

        if (GUI.Button(new Rect(20, 100, 200, 40),
            "Clone Troll"))
        {
            SpawnClone(trollPrefab);
        }

        if (GUI.Button(new Rect(20, 150, 200, 40),
            "Clone Orc"))
        {
            SpawnClone(orcPrefab);
        }
    }
}