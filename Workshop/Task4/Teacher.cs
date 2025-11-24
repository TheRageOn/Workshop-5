using System;

public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Cannot be overridden because it is NOT virtual
    public void SalaryInfo()
    {
        Console.WriteLine("Teacher salary is provided monthly.");
    }
}
