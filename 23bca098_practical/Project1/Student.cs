using System;

public class Student
{
    public int RollNo { get; set; }
    public string Name { get; set; }
    public double Marks { get; set; }

    public Student(int rollNo, string name, double marks)
    {
        RollNo = rollNo;
        Name = name;
        Marks = marks;
    }

    public void Display()
    {
        Console.WriteLine("Roll No: " + RollNo);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Marks: " + Marks);
        Console.WriteLine("------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student(101, "Madhav Trivedi", 85.5);
        Student student2 = new Student(102, "Dhaval Lalvani", 92.3);
        
        Console.WriteLine("Student Details:");
        Console.WriteLine();
        
        student1.Display();
        student2.Display();
        
        // Test PrimeChecker
        Console.WriteLine("\nPrime Number Tests:");
        int[] testNumbers = { 2, 3, 4, 17, 25, 29 };
        foreach (int num in testNumbers)
        {
            Console.WriteLine(num + " is " + (PrimeChecker.IsPrime(num) ? "prime" : "not prime"));
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}