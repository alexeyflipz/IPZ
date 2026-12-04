using UnityEngine;
using System.Collections.Generic;

public class Lab4_Arrays : MonoBehaviour
{
    public int[] grades = { 90, 85, 78, 92, 95 };

    void Start()
    {
        // Array
        int[] numbers = { 10, 25, 5, 30, 15 };
        int sum = 0;
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            Debug.Log("Number: " + numbers[i]);
            sum += numbers[i];

            if (numbers[i] > max)
                max = numbers[i];
        }

        Debug.Log("Sum: " + sum);
        Debug.Log("Average: " + (float)sum / numbers.Length);
        Debug.Log("Max: " + max);

        // String array
        string[] names = { "Anna", "Bohdan", "Ira" };

        foreach (string name in names)
            Debug.Log("Hello, " + name);

        // List
        List<int> prices = new List<int>();

        prices.Add(5);
        prices.Add(10);
        prices.Add(20);
        prices.Add(30);

        Debug.Log("Count: " + prices.Count);

        prices.Remove(10);

        Debug.Log("After Remove: " + string.Join(", ", prices));

        if (prices.Contains(20))
            Debug.Log("Value found");

        // Filtering
        List<int> results = new List<int>();

        foreach (int price in prices)
        {
            if (price > 10)
                results.Add(price);
        }

        Debug.Log("Filtered: " + string.Join(", ", results));

        // Student grades
        List<int> studentGrades = new List<int>(grades);
        int gradeSum = 0;

        foreach (int grade in studentGrades)
            gradeSum += grade;

        float average = (float)gradeSum / studentGrades.Count;

        Debug.Log("Grade average: " + average);

        if (average >= 85)
            Debug.Log("Grade: Excellent");
        else if (average >= 60)
            Debug.Log("Grade: Passed");
        else
            Debug.Log("Grade: Failed");
    }
}