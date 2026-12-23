using System.Globalization;

namespace OOPPrinciples;

class Program
{
    static void Main()
    {
        // Keep the decimal separator in the workshop's NPR examples consistent.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        // Task 1 — Encapsulation
        BankAccount account = new BankAccount("ACC-1001", 500);
        Console.WriteLine($"Account: {account.AccountNumber}, Balance: NPR{account.Balance:F2}");
        account.Deposit(250);
        account.Withdraw(100);
        account.Withdraw(1000);
        account.Deposit(-50);
        Console.WriteLine($"Final balance: NPR{account.Balance:F2}");
        Console.WriteLine();

        // Task 2 — Inheritance
        VehicleDemo.Vehicle[] vehicles =
        [
            new VehicleDemo.Car { Brand = "Toyota", Speed = 180, Seats = 5 },
            new VehicleDemo.Motorcycle { Brand = "Yamaha", Speed = 220, HasFairing = true }
        ];
        foreach (VehicleDemo.Vehicle vehicle in vehicles)
        {
            vehicle.Start();
            vehicle.DisplayInfo();
            vehicle.Stop();
            Console.WriteLine();
        }

        // Task 3a — Overload selection depends on the arguments.
        Printer printer = new Printer();
        printer.Print("Hello from Print(string)");
        printer.Print(42);
        printer.Print("Repeat me", 3);
        Console.WriteLine();

        // Task 3b — The runtime type determines which Teaching method runs.
        Teacher[] teachers =
        [
            new NepaliTeacher { Name = "Hari" },
            new EnglishTeacher { Name = "Emma" }
        ];
        foreach (Teacher teacher in teachers)
        {
            teacher.Teaching();
            teacher.SalaryInfo();
        }
        Console.WriteLine();

        // Task 4 — Abstraction
        AbstractionDemo.Vehicle[] motorVehicles =
        [
            new AbstractionDemo.Car(),
            new AbstractionDemo.Bike()
        ];
        foreach (AbstractionDemo.Vehicle vehicle in motorVehicles)
        {
            vehicle.Display();
            vehicle.StartEngine();
            vehicle.StopEngine();
            Console.WriteLine();
        }

        // Task 5 — A store holds different devices through a common base class.
        ElectronicsStore store = new ElectronicsStore();
        Laptop laptop = new Laptop("Dell", 999.99);
        Smartphone phone = new Smartphone("Samsung", 699.50);

        store.AddDevice(laptop);
        store.AddDevice(phone);
        store.ShowAllDeviceDetails();
        store.RemoveDevice(phone);
        store.ShowAllDeviceDetails();
    }
}
