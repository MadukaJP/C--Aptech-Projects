
class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }

    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    public override string ToString() => $"Name: {Name}, Salary: {Salary}";
}

class EmployeeDatabase
{
    private Dictionary<int, Employee> employees = new Dictionary<int, Employee>();
    public event EventHandler<string>? EmployeeChanged;

    public void AddEmployee(int id, string name, double salary)
    {
        employees[id] = new Employee(name, salary);
        EmployeeChanged?.Invoke(this, $"Added employee: {name}");
    }

    public void UpdateEmployee(int id, string name, double salary)
    {
        if (employees.ContainsKey(id))
        {
            employees[id] = new Employee(name, salary);
            EmployeeChanged?.Invoke(this, $"Updated employee: {name}");
        }
        else
            Console.WriteLine("Employee not found.");
    }

    public void DeleteEmployee(int id)
    {
        if (employees.Remove(id, out var employee))
            EmployeeChanged?.Invoke(this, $"Removed employee: {employee.Name}");
        else
            Console.WriteLine("Employee not found.");
    }

    public void DisplayEmployees()
    {
        foreach (var emp in employees)
            Console.WriteLine($"ID: {emp.Key}, {emp.Value}");
    }

    public static void Run()
    {
        EmployeeDatabase db = new EmployeeDatabase();
        db.EmployeeChanged += (sender, message) => Console.WriteLine($"Log: {message}");

        db.AddEmployee(1, "Alice", 50000);
        db.AddEmployee(2, "Bob", 60000);
        db.DisplayEmployees();

        db.UpdateEmployee(1, "Alice Smith", 55000);
        db.DisplayEmployees();

        db.DeleteEmployee(2);
        db.DisplayEmployees();

        db.DeleteEmployee(3); // Test non-existent ID
    }
}
