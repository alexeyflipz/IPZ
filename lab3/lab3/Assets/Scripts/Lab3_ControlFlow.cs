using UnityEngine;

public class Lab3_ControlFlow : MonoBehaviour
{
    public int score = 15;
    public int level = 2;

    void Start()
    {
        if (score > 10)
            Debug.Log("You win!");
        else
            Debug.Log("Score is too low");

        switch (level)
        {
            case 1:
                Debug.Log("Easy");
                break;
            case 2:
                Debug.Log("Medium");
                break;
            case 3:
                Debug.Log("Hard");
                break;
            default:
                Debug.Log("Invalid level");
                break;
        }

        for (int i = 1; i <= 5; i++)
        {
            Debug.Log("For: " + i);
        }

        int j = 5;
        while (j >= 1)
        {
            Debug.Log("While: " + j);
            j--;
        }

        int[] numbers = { 5, 3, 1, 0 };
        int k = 0;
        int number;

        do
        {
            number = numbers[k];
            Debug.Log("Number: " + number);
            k++;
        } while (number != 0 && k < numbers.Length);

        int sum = 0;

        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
                sum += i;
        }

        Debug.Log("Sum of even numbers: " + sum);
    }
}