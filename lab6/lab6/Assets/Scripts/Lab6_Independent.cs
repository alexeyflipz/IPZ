using UnityEngine;

public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public Car(string brand, int year, int mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    public void Drive(int distance)
    {
        Mileage += distance;
    }

    public void ShowInfo()
    {
        Debug.Log(Brand + ", Year: " + Year +
                  ", Mileage: " + Mileage + " km");
    }
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Debug.Log(Title + ", Author: " + Author +
                  ", Year: " + Year);
    }
}

public class Lab6_Independent : MonoBehaviour
{
    void Start()
    {
        Car car = new Car("Audi 80", 1990, 200000);

        car.ShowInfo();
        car.Drive(150);
        car.ShowInfo();

        Book[] books =
        {
            new Book("1984", "George Orwell", 1949),
            new Book("The Hobbit", "J.R.R. Tolkien", 1937),
            new Book("Dune", "Frank Herbert", 1965)
        };

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }
    }
}