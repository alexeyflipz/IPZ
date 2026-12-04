using UnityEngine;

public class Student
{
    private string name;
    private int age;
    private double grade;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    public void ShowInfo()
    {
        Debug.Log("Name: " + Name +
                  ", Age: " + Age +
                  ", Grade: " + Grade);
    }
}

public class Rectangle
{
    public float width;
    public float height;

    public Rectangle(float w, float h)
    {
        width = w;
        height = h;
    }

    public float CalculateArea()
    {
        return width * height;
    }
}

public class Lab6_Classes : MonoBehaviour
{
    void Start()
    {
        Student student = new Student("Alex", 20, 85);
        student.ShowInfo();

        student.Grade = 95;
        Debug.Log("Updated grade: " + student.Grade);

        Student[] students =
        {
            new Student("Alex", 20, 95),
            new Student("Anna", 19, 90),
            new Student("Bohdan", 21, 88)
        };

        foreach (Student s in students)
        {
            s.ShowInfo();
        }

        Rectangle r1 = new Rectangle(5, 4);
        Rectangle r2 = new Rectangle(7, 3);

        Debug.Log("Rectangle 1 area: " + r1.CalculateArea());
        Debug.Log("Rectangle 2 area: " + r2.CalculateArea());
    }
}