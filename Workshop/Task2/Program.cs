using System;

class Program
{
    static void Main(string[] args)
    {
        // Object of Car
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 180;
        car.Seats = 5;

        // Object of Motorcycle
        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 120;
        bike.HasCarrier = true;

        // Demonstrate base class methods (reusability)
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("--------------------------");

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}
