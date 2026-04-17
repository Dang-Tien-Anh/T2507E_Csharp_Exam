namespace T2507E_Exam;

using System;

public class Cylinder
{
    public double Radius { get; set; }
    public double Height { get; set; }
    public double BaseArea { get; private set; }
    public double LateralArea { get; private set; }
    public double TotalArea { get; private set; }
    public double Volume { get; private set; }

    public void Process()
    {
        BaseArea = Radius * Radius * Math.PI;
        LateralArea = 2 * Math.PI * Radius * Height;
        TotalArea = 2 * Math.PI * Radius * (Height + Radius);
        Volume = Math.PI * Radius * Radius * Height;
    }

    public void Result()
    {
        Console.WriteLine("\nCylinder Characteristics");
        Console.WriteLine($"Radius: {Radius}  Height: {Height}");
        Console.WriteLine($"Base: {BaseArea:F2}  Lateral: {LateralArea:F2}  Total: {TotalArea:F2}  Volume: {Volume:F2}");
    }
}
