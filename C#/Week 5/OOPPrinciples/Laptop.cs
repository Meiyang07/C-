namespace OOPPrinciples;

public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop | Brand: {Brand} | Price: NPR{Price:F2}");
    }

    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery mode is on.");
    }
}
