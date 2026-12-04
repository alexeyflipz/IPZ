using UnityEngine;

public class Lab3_Independent : MonoBehaviour
{
    public int number = 7;
    public int N = 10;
    public int month = 12;

    void Start()
    {
        // Even or odd
        if (number % 2 == 0)
            Debug.Log(number + " is even");
        else
            Debug.Log(number + " is odd");

        // Sum from 1 to N
        int sum = 0;

        for (int i = 1; i <= N; i++)
            sum += i;

        Debug.Log("Sum from 1 to " + N + ": " + sum);

        // Season
        switch (month)
        {
            case 12:
            case 1:
            case 2:
                Debug.Log("Winter");
                break;

            case 3:
            case 4:
            case 5:
                Debug.Log("Spring");
                break;

            case 6:
            case 7:
            case 8:
                Debug.Log("Summer");
                break;

            case 9:
            case 10:
            case 11:
                Debug.Log("Autumn");
                break;

            default:
                Debug.Log("Invalid month");
                break;
        }

        // Multiplication table
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log("5 x " + i + " = " + (5 * i));
        }
    }
}