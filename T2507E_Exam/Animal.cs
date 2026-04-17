namespace T2507E_Exam;

public class Animal
{
    public int weight;
    public string name;

    public void SetMe(int w, string n)
    {
        weight = w;
        name = n;
    }

    public void Show()
    {
        Console.WriteLine($"Name: {name}, Weight {weight}");
    }
}
