using System;

interface IPayroll
{
    void ShowSalary();
}

class Employee
{
    public int id;
    public string name;

    public Employee(int i, string n)
    {
        id = i;
        name = n;
    }
}

class FullTime : Employee, IPayroll
{
    int salary;

    public FullTime(int i, string n, int s) : base(i, n)
    {
        salary = s;
    }

    public void ShowSalary()
    {
        Console.WriteLine("Full Time Employee");
        Console.WriteLine("ID : " + id);
        Console.WriteLine("Name : " + name);
        Console.WriteLine("Salary : " + salary);
    }
}

class PartTime : Employee, IPayroll
{
    int hours, rate;

    public PartTime(int i, string n, int h, int r) : base(i, n)
    {
        hours = h;
        rate = r;
    }

    public void ShowSalary()
    {
        Console.WriteLine("Part Time Employee");
        Console.WriteLine("ID : " + id);
        Console.WriteLine("Name : " + name);
        Console.WriteLine("Salary : " + (hours * rate));
    }
}

class EmployeePayroll
{
    static void Main(string[] args)
    {
        IPayroll e1 = new FullTime(451, "Jeel", 150000);
        IPayroll e2 = new PartTime(312, "Yash", 8, 150);

        e1.ShowSalary();
        Console.WriteLine();

        e2.ShowSalary();
    }
}
