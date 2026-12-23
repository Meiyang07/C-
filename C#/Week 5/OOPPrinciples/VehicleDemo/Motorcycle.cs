namespace OOPPrinciples.VehicleDemo;

public class Motorcycle : Vehicle
{
    public bool HasFairing;

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Type: Motorcycle, Fairing: {HasFairing}");
    }
}
