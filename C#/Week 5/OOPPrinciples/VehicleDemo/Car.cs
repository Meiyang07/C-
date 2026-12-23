namespace OOPPrinciples.VehicleDemo;

public class Car : Vehicle
{
    public int Seats;

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Type: Car, Seats: {Seats}");
    }
}
