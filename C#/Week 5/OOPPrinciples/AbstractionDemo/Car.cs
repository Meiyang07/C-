namespace OOPPrinciples.AbstractionDemo;

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started: vroom!");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}
