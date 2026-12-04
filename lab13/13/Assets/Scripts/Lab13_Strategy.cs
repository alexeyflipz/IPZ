using UnityEngine;

public interface IAttackStrategy
{
    void Attack();
}

public class MeleeAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player attacks with sword!");
    }
}

public class RangedAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player shoots an arrow!");
    }
}

public class MagicAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player casts a fireball!");
    }
}

public class LightningAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player casts lightning!");
    }
}

public class Player
{
    private IAttackStrategy attackStrategy;

    public void SetStrategy(IAttackStrategy strategy)
    {
        attackStrategy = strategy;
    }

    public void Attack()
    {
        attackStrategy?.Attack();
    }
}

public class Lab13_Strategy : MonoBehaviour
{
    private Player player;
    private string currentStrategy = "Melee";

    void Start()
    {
        player = new Player();
        player.SetStrategy(new MeleeAttack());

        Debug.Log("Default strategy: Melee");
    }

    void ChangeStrategy(IAttackStrategy strategy, string name)
    {
        player.SetStrategy(strategy);
        currentStrategy = name;

        Debug.Log("Strategy changed: " + name);
    }

    void OnGUI()
    {
        if (player == null)
            return;

        GUI.Label(new Rect(20, 20, 300, 30),
            "Current strategy: " + currentStrategy);

        if (GUI.Button(new Rect(20, 60, 200, 40),
            "Melee Attack"))
        {
            ChangeStrategy(new MeleeAttack(), "Melee");
        }

        if (GUI.Button(new Rect(20, 110, 200, 40),
            "Ranged Attack"))
        {
            ChangeStrategy(new RangedAttack(), "Ranged");
        }

        if (GUI.Button(new Rect(20, 160, 200, 40),
            "Magic Attack"))
        {
            ChangeStrategy(new MagicAttack(), "Magic");
        }

        if (GUI.Button(new Rect(20, 210, 200, 40),
            "Lightning Attack"))
        {
            ChangeStrategy(new LightningAttack(), "Lightning");
        }

        if (GUI.Button(new Rect(20, 270, 200, 40),
            "ATTACK"))
        {
            player.Attack();
        }
    }
}