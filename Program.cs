using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Rocket Trajectory Calculator");

        Console.Write("Enter velocity (m/s): ");
        double velocity = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter launch angle (degrees): ");
        double angle = Convert.ToDouble(Console.ReadLine());

        double angleRad = angle * Math.PI / 180;
        double g = 9.81;

        double height = (Math.Pow(velocity, 2) * Math.Pow(Math.Sin(angleRad), 2)) / (2 * g);

        Console.WriteLine($"Maximum Height: {height:F2} meters");
    }
}

