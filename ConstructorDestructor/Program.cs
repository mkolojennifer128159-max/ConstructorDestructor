using System;

class Employee
{
    int id;
    string name;

    // Constructor
    public Employee(int i, string n)
    {
        id = i;
        name = n;
        Console.WriteLine("Constructor called");
    }

    public void Display()
    {
        Console.WriteLine("ID: " + id);
        Console.WriteLine("Name: " + name);
    }

    // Destructor
    ~Employee()
    {
        Console.WriteLine("Destructor called");
    }
}

class Program
{
    static void Main()
    {
        Employee emp1 = new Employee(101, "Amit");
        emp1.Display();

        Console.WriteLine("End of Main method");
    }
}