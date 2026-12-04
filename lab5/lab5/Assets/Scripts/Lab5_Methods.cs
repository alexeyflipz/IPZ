using UnityEngine;

public class Lab5_Methods : MonoBehaviour
{
    void Start()
    {
        Hello();

        GreetUser("Alex");
        GreetUser("Bohdan");

        int product = Multiply(5, 4);
        Debug.Log("Product: " + product);

        int result;
        Square(6, out result);
        Debug.Log("Square: " + result);

        int value = 10;
        Increase(ref value);
        Debug.Log("After ref: " + value);

        int[] numbers = { 1, 2, 3, 4, 5, 6 };
        Debug.Log("Sum of even: " + SumEven(numbers));

        Debug.Log("Min: " + Minimum(10, 20, 30));
        Debug.Log("Max: " + Maximum(10, 20, 30));
        Debug.Log("Average: " + Average(10, 20, 30));
    }

    void Hello()
    {
        Debug.Log("Hello, World!");
    }

    void GreetUser(string name)
    {
        Debug.Log("Hello, " + name + "!");
    }

    int Multiply(int a, int b)
    {
        return a * b;
    }

    void Square(int value, out int result)
    {
        result = value * value;
    }

    void Increase(ref int value)
    {
        value += 5;
    }

    int SumEven(int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                sum += n;
        }

        return sum;
    }

    int Minimum(int a, int b, int c)
    {
        return Mathf.Min(a, Mathf.Min(b, c));
    }

    int Maximum(int a, int b, int c)
    {
        return Mathf.Max(a, Mathf.Max(b, c));
    }

    float Average(int a, int b, int c)
    {
        return (a + b + c) / 3f;
    }
}