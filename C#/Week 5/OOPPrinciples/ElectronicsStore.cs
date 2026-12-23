namespace OOPPrinciples;

public class ElectronicsStore
{
    private readonly List<ElectronicDevice> devices = [];

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"Added: {device.Brand}");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
        {
            Console.WriteLine($"Removed: {device.Brand}");
        }
        else
        {
            Console.WriteLine($"Device not found: {device.Brand}");
        }
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("--- All devices ---");
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();

            // Pattern matching gives access to the features of each specific device.
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }
        }
    }
}
