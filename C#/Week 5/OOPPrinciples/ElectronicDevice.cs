namespace OOPPrinciples;

public abstract class ElectronicDevice
{
    private readonly string brand;
    private readonly double price;

    protected ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    public string Brand => brand;
    public double Price => price;

    public abstract void ShowInfo();
}
