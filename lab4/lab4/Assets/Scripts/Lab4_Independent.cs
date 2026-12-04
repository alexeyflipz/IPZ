using UnityEngine;
using System.Collections.Generic;

public class Lab4_Independent : MonoBehaviour
{
    void Start()
    {
        // Minimum value
        int[] numbers = { 12, 7, 24, 3, 18 };
        int min = numbers[0];

        foreach (int n in numbers)
        {
            if (n < min)
                min = n;
        }

        Debug.Log("Minimum: " + min);

        // Random numbers and sorting
        List<int> randomNumbers = new List<int>();

        for (int i = 0; i < 10; i++)
            randomNumbers.Add(Random.Range(1, 101));

        Debug.Log("Before sorting: " +
                  string.Join(", ", randomNumbers));

        randomNumbers.Sort();

        Debug.Log("After sorting: " +
                  string.Join(", ", randomNumbers));

        // Sum of even numbers
        int sum = 0;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                sum += n;
        }

        Debug.Log("Sum of even numbers: " + sum);

        // Combining two lists
        List<int> list1 = new List<int> { 1, 2, 3 };
        List<int> list2 = new List<int> { 4, 5, 6 };

        list1.AddRange(list2);

        Debug.Log("Combined list: " +
                  string.Join(", ", list1));
    }
}