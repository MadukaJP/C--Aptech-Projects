// File: Program.cs
using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            // Q1
            Console.WriteLine("Question 1:");
            MathOperations.Run();



            // Q2
            Console.WriteLine("\nQuestion 2:");
            Counter.Run();



            // Q3
            Console.WriteLine("\nQuestion 3:");
            StudentDictionary.Run();



            // Q4
            Console.WriteLine("\nQuestion 4:");
            GenericBox.Run();



            // Q5
            Console.WriteLine("\nQuestion 5:");
            OddNumberIterator.Run();


            // Q7
            Console.WriteLine("\nQuestion 7:");
            NumberFilter.Run();

            // Q8
            Console.WriteLine("\nQuestion 8:");
            StringExtensionDemo.Run();


            // Part 3
            Console.WriteLine("\n\nPart 3:");
            StudentManagement.Run();


            // Part 4
            Console.WriteLine("\n\nPart 4:");
            EmployeeDatabase.Run();
        }
    }
}