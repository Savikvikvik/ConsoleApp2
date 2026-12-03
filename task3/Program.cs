Employee[] staff =
{
    new Manager("Иван"),
    new Developer("Анна", 160, 500),
    new Developer("Олег", 120, 450)
};

double totalSalary = 0;
for (int i = 0; i < staff.Length; i++)
{
    double salary = staff[i].GetSalary();
    Console.WriteLine($"{staff[i].Name}: {salary} руб.");
    totalSalary += salary;
}

Console.WriteLine("Общая зарплата компании: " + totalSalary);

public class Employee
{
    public string Name;

    public Employee(string name)
    {
        Name = name;
    }

    public virtual double GetSalary()
    {
        return 0;
    }
}

public class Manager : Employee
{
    public Manager(string name) : base(name) { }

    public override double GetSalary()
    {
        return 50000;
    }
}

public class Developer : Employee
{
    public int HoursWorked;
    public double HourlyRate;

    public Developer(string name, int hoursWorked, double hourlyRate) : base(name)
    {
        HoursWorked = hoursWorked;
        HourlyRate = hourlyRate;
    }

    public override double GetSalary()
    {
        return HoursWorked * HourlyRate;
    }
}