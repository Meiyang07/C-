namespace OOPPrinciples.VehicleDemo;

public class Vehicle
{
    public string Brand { get; set; } = "";
    public double Speed { get; set; }

    public void Start()
    {
        Console.WriteLine($"{Brand} is starting.");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} has stopped.");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Vehicle — Brand: {Brand}, Speed: {Speed} km/h");
    }
}
