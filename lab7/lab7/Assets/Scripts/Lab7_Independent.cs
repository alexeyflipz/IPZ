using UnityEngine;

public class Vehicle
{
    public virtual void Move()
    {
        Debug.Log("Vehicle is moving");
    }
}

public class Car : Vehicle
{
    public int EnginePower { get; set; }

    public override void Move()
    {
        base.Move();
        Debug.Log("Car is driving");
        Debug.Log("Engine power: " + EnginePower + " HP");
    }
}

public class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public override void Move()
    {
        base.Move();
        Debug.Log("Bicycle is moving");
        Debug.Log("Number of gears: " + NumberOfGears);
    }
}

public class Lab7_Independent : MonoBehaviour
{
    void Start()
    {
        Car car = new Car { EnginePower = 150 };
        Bicycle bicycle = new Bicycle { NumberOfGears = 21 };

        Vehicle[] vehicles = { car, bicycle };

        foreach (Vehicle v in vehicles)
        {
            v.Move();
        }
    }
}