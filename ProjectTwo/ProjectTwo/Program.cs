using System;
using System;
using School;
using LibrarySystem;

namespace School
{
    class Teacher
    {
        public string Name { get; set; }

        public Teacher(string name)
        {
            Name = name;
        }
    }
}

public record Person(string Name, int Age);
class Program
{
    static void Main()
    {
        // Question 1
        Console.WriteLine("\nQuestion 1: ");
        Student student = new Student { Name = "Alice", Age = 20 };
        Console.WriteLine($"Name: {student.Name}, Age: {student.Age}");




        // Question 2
        Console.WriteLine("\nQuestion 2: ");
        Book book = new Book("C# Basics", "Mark");
        Console.WriteLine($"Book: {book.Title}, Author: {book.Author}");




        // Question 3
        Console.WriteLine("\nQuestion 3: ");
        Team team = new Team();
        team[0] = "John";
        team[1] = "Mary";
        team[2] = "Sam";
        team[3] = "Lisa";
        team[4] = "Tom";

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Player {i}: {team[i]}");
        }




        // Question 4
        Console.WriteLine("\nQuestion 4: ");
        var p1 = new Person("John", 25);
        var p2 = p1 with { Age = 26 };

        Console.WriteLine(p1);
        Console.WriteLine(p2);



        // Question 5
        Console.WriteLine("\nQuestion 5: ");
        Teacher teacher = new Teacher("Ms. Smith");
        Console.WriteLine($"Teacher: {teacher.Name}");




        // Question 6
        Console.WriteLine("\nQuestion 6: ");
        try
        {
            Console.Write("Enter first number: ");
            string? input1 = Console.ReadLine();
            if (input1 == null)
                throw new FormatException("Input cannot be null.");
            int num1 = int.Parse(input1);

            Console.Write("Enter second number: ");
            string? input2 = Console.ReadLine();
            if (input2 == null)
                throw new FormatException("Input cannot be null.");
            int num2 = int.Parse(input2);

            double result = (double)num1 / num2;
            Console.WriteLine($"Result: {result:F2}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Invalid input. Please enter numbers.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Operation completed");
        }






        // Question 7
        Console.WriteLine("\nQuestion 7: ");
        BankAccount account = new BankAccount(100);
        try
        {
            account.Withdraw(150);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message);
        }






        // Part 3
        Console.WriteLine("\nPart 3: ");
        Library library = new Library();
        try
        {
            library[0] = new BookRecord("C# Basics", "Mark");
            library[1] = new BookRecord("Java Guide", "Jane");
            library[2] = new BookRecord("Python Intro", "Sam");
            library[3] = new BookRecord("Data Science", "Lisa");
            library[4] = new BookRecord("AI Essentials", "Tom");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Book {i}: {library[i].Title} by {library[i].Author}");
            }

            // Test out of range index
            Console.WriteLine(library[5].Title);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }





        // Part 4
        Console.WriteLine("\nPart 4: ");
         University university = new University();
        try
        {
            university[0] = new Course("Calculus", 3);
            university[1] = new Course("Physics", 4);
            university[2] = new Course("Programming", 3);

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Course {i}: {university[i].CourseName}, {university[i].CreditHours} hours");
            }

            // Test out-of-range index
            Console.WriteLine(university[5].CourseName);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}