using System;

record Course(string CourseName, int CreditHours);

class University
{
    private Course[] courses = new Course[3];

    public Course this[int index]
    {
        get
        {
            if (index < 0 || index >= courses.Length)
                throw new IndexOutOfRangeException("Error: Course index out of range");
            return courses[index];
        }
        set
        {
            if (index < 0 || index >= courses.Length)
                throw new IndexOutOfRangeException("Error: Course index out of range");
            courses[index] = value;
        }
    }
}

