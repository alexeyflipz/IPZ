using UnityEngine;

public class Lab5_Independent : MonoBehaviour
{
    void Start()
    {
        Debug.Log("17 is prime: " + IsPrime(17));
        Debug.Log("12 is prime: " + IsPrime(12));

        int[] numbers = { 12, 7, 35, 18, 9 };
        Debug.Log("Maximum: " + FindMax(numbers));

        Debug.Log("Vowels: " + CountVowels("Hello World"));

        MultiplicationTable(5);
    }

    // Prime number
    bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    // Maximum array element
    int FindMax(int[] numbers)
    {
        int max = numbers[0];

        foreach (int n in numbers)
        {
            if (n > max)
                max = n;
        }

        return max;
    }

    // Counting vowels
    int CountVowels(string text)
    {
        int count = 0;
        string vowels = "aeiouаеєиіїоуюя";

        foreach (char c in text.ToLower())
        {
            if (vowels.Contains(c.ToString()))
                count++;
        }

        return count;
    }

    // Multiplication table
    void MultiplicationTable(int n)
    {
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log(n + " x " + i + " = " + (n * i));
        }
    }
}