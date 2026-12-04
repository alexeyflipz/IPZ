using UnityEngine;
using System.Collections.Generic;

public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Enemy took " + amount + " damage!");
    }
}

public class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Player lost " + amount + " HP");
    }
}

public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Boss took " + amount + " damage. Boss enraged!");
    }
}

public abstract class Weapon
{
    protected string name;

    public abstract void Attack();

    public void ShowInfo()
    {
        Debug.Log("Weapon: " + name);
    }
}

public class Sword : Weapon
{
    public Sword()
    {
        name = "Sword";
    }

    public override void Attack()
    {
        Debug.Log("Swing sword!");
    }
}

public class Bow : Weapon
{
    public Bow()
    {
        name = "Bow";
    }

    public override void Attack()
    {
        Debug.Log("Shoot arrow!");
    }
}

public interface IMovable
{
    void Move();
}

public interface IAttackable
{
    void Attack();
}

public class Character : IMovable, IAttackable
{
    public void Move()
    {
        Debug.Log("Character is moving");
    }

    public void Attack()
    {
        Debug.Log("Character is attacking");
    }
}

public class Lab8_Interfaces : MonoBehaviour
{
    void Start()
    {
        List<IDamageable> targets = new List<IDamageable>
        {
            new Player(),
            new Enemy(),
            new Boss()
        };

        foreach (IDamageable target in targets)
        {
            target.TakeDamage(25);
        }

        Weapon[] weapons = { new Sword(), new Bow() };

        foreach (Weapon weapon in weapons)
        {
            weapon.ShowInfo();
            weapon.Attack();
        }

        Character character = new Character();
        character.Move();
        character.Attack();
    }
}