using System;

class Program
{
    static void Main(string[] args)
    {
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Ram";
        Console.WriteLine("Nepali Teacher Name: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine("----------------------------");

        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John";
        Console.WriteLine("English Teacher Name: " + et.Name);
        et.Teaching();  // Inherits base class method
        et.SalaryInfo();

        Console.ReadLine();
    }
}
