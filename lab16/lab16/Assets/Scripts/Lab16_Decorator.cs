using UnityEngine;

public interface IWeapon
{
    void Attack();
}

public class BasicWeapon : IWeapon
{
    public void Attack()
    {
        Debug.Log("Sword attack!");
    }
}

public class FireDecorator : IWeapon
{
    private IWeapon weapon;

    public FireDecorator(IWeapon weapon)
    {
        this.weapon = weapon;
    }

    public void Attack()
    {
        weapon.Attack();
        Debug.Log("...and adds fire damage!");
    }
}

public class IceDecorator : IWeapon
{
    private IWeapon weapon;

    public IceDecorator(IWeapon weapon)
    {
        this.weapon = weapon;
    }

    public void Attack()
    {
        weapon.Attack();
        Debug.Log("...and slows the enemy!");
    }
}

public class Lab16_Decorator : MonoBehaviour
{
    void Start()
    {
        IWeapon sword = new BasicWeapon();

        Debug.Log("=== Basic weapon ===");
        sword.Attack();

        IWeapon fireSword = new FireDecorator(sword);

        Debug.Log("=== Fire weapon ===");
        fireSword.Attack();

        IWeapon iceSword = new IceDecorator(sword);

        Debug.Log("=== Ice weapon ===");
        iceSword.Attack();

        IWeapon iceFireSword = new IceDecorator(fireSword);

        Debug.Log("=== Fire + Ice weapon ===");
        iceFireSword.Attack();
    }
}