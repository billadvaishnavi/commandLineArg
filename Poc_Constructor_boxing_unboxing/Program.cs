using System;
class Person
{
    int id;
    string name;

    // Default constructor
    public Person() : this(0, "Default")
    {
        Console.WriteLine("Default constructor called");
    }

    // Parameterized constructor
    public Person(int id, string name)
    {
        this.id = id;
        this.name = name;
        Console.WriteLine("Parameterized constructor called");
    }
    public void Display()
    {
        Console.WriteLine("Id: " + id + " Name: " + name);
    }
}
class Program
{
    static void Main()
    {
        // Boxing example
        int num = 10;
        object obj = num;
        Console.WriteLine("Boxed value: " + obj);

        // Unboxing example
        int num2 = (int)obj;
        Console.WriteLine("Unboxed value: " + num2);

        // Creating object using default constructor
        Person p1 = new Person();
        p1.Display();

        // Creating object using parameterized constructor
        Person p2 = new Person(1, "Vaish");
        p2.Display();
    }
}