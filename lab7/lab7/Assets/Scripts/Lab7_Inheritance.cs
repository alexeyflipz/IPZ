using UnityEngine;

public class Character
{
    public string name;
    public int health;

    public virtual void ShowInfo()
    {
        Debug.Log("Name: " + name + ", Health: " + health);
    }

    public virtual void Action()
    {
        Debug.Log("Character action");
    }
}

public class Warrior : Character
{
    public int strength;

    public void Attack()
    {
        Debug.Log("Warrior attacks!");
    }

    public override void Action()
    {
        Attack();
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("Strength: " + strength);
    }
}

public class Mage : Character
{
    public int mana;

    public void CastSpell()
    {
        Debug.Log("Mage casts a spell!");
    }

    public override void Action()
    {
        CastSpell();
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("Mana: " + mana);
    }
}

public class Healer : Character
{
    public int healingPower;

    public void Heal()
    {
        Debug.Log("Healing ally...");
    }

    public override void Action()
    {
        Heal();
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("Healing power: " + healingPower);
    }
}

public class Lab7_Inheritance : MonoBehaviour
{
    void Start()
    {
        Warrior warrior = new Warrior
        {
            name = "Arthur",
            health = 100,
            strength = 50
        };

        Mage mage = new Mage
        {
            name = "Merlin",
            health = 80,
            mana = 150
        };

        Healer healer = new Healer
        {
            name = "Priest",
            health = 90,
            healingPower = 40
        };

        Character[] characters = { warrior, mage, healer };

        foreach (Character c in characters)
        {
            c.ShowInfo();
            c.Action();
        }
    }
}