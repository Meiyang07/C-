namespace OOPPrinciples;

public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone | Brand: {Brand} | Price: NPR{Price:F2}");
    }

    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera enabled.");
    }
}
