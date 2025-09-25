
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString() => $"Name: {Name}, Age: {Age}";
    }

    class StudentManagement
    {
        public static IEnumerable<Student> GetStudentsAbove18(List<Student> students)
        {
            foreach (var student in students)
                if (student.Age > 18)
                    yield return student;
        }

        public static void Run()
        {
            List<Student> students = new List<Student>
            {
                new Student("Alice", 20),
                new Student("Bob", 17),
                new Student("Amy", 19),
                new Student("Charlie", 16)
            };

            Console.WriteLine("Students above 18:");
            foreach (var student in GetStudentsAbove18(students))
                Console.WriteLine(student);

            Console.WriteLine("\nNames starting with 'A':");
            var namesWithA = students.Where(s => s.Name.StartsWith("A")).Select(s => s.Name);
            foreach (var name in namesWithA)
                Console.WriteLine(name);
        }
    }
