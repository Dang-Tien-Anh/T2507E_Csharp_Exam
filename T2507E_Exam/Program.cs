using T2507E_Exam;

public class Program
{
    static void Main()
    {
        Cylinder c = new Cylinder();

        Console.WriteLine("Enter the dimensions of the cylinder");
        Console.Write("Radius: ");
        c.Radius = Convert.ToDouble(Console.ReadLine());

        Console.Write("Height: ");
        c.Height = Convert.ToDouble(Console.ReadLine());

        c.Process();
        c.Result();
        
        
        Tiger t = new Tiger(100, "tiger");
        Lion l = new Lion(200, "lion");

        t.Show();
        l.Show();
        
    }
}
