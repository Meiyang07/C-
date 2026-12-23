# Week 5 research — SOLID in an electronics store

These C# examples answer [Section 6.4 of the lecture notes](Week%205%20Lecture%20Notes.md#64-research-solid). Each pair shows a design problem and a change that addresses it.

## S — Single responsibility

A change to the tax rate and a change to the printed receipt have different owners. Combining the calculation and the printing makes both changes affect the same class.

```csharp
// Problem
class CheckoutPrinter
{
    public void Print(decimal price, decimal taxRate)
        => Console.WriteLine($"NPR {price * (1 + taxRate):F2}");
}

// Improvement
class Checkout
{
    public decimal Total(decimal price, decimal taxRate) => price * (1 + taxRate);
}

class ReceiptPrinter
{
    public void Print(decimal total) => Console.WriteLine($"NPR {total:F2}");
}
```

A test can now check that a price of 100 with a tax rate of 0.13 gives 113 without capturing console output.

## O — Open/closed

A switch on promotion names requires an edit every time the store launches a promotion. Giving each discount its own implementation lets the existing pricing method handle a new promotion unchanged.

```csharp
// Problem
class FixedPricing
{
    public decimal FinalPrice(decimal price, string promotion) => promotion switch
    {
        "Festival" => price * 0.80m,
        "Seasonal" => price * 0.90m,
        _ => price
    };
}

// Improvement
interface IDiscount { decimal Apply(decimal price); }

class Festival : IDiscount
{
    public decimal Apply(decimal price) => price * 0.80m;
}

class Seasonal : IDiscount
{
    public decimal Apply(decimal price) => price * 0.90m;
}

class Pricing
{
    public decimal FinalPrice(decimal price, IDiscount discount) => discount.Apply(price);
}
```

## L — Liskov substitution

A caller that receives a rechargeable device expects to be able to charge it. A plug-in monitor that always throws breaks that promise. Give all devices a shared power-on operation and reserve charging for rechargeable devices.

```csharp
// Problem
class RechargeableDevice
{
    public virtual void Charge() => Console.WriteLine("Charging");
}

class PlugInMonitor : RechargeableDevice
{
    public override void Charge() => throw new NotSupportedException();
}

// Improvement
abstract class Device
{
    public abstract void PowerOn();
}

interface IRechargeable { void Charge(); }

class Monitor : Device
{
    public override void PowerOn() => Console.WriteLine("Display on");
}

class Phone : Device, IRechargeable
{
    public override void PowerOn() => Console.WriteLine("Phone on");
    public void Charge() => Console.WriteLine("Charging");
}
```

Either subclass can stand in for a `Device`. A charging station can accept an `IRechargeable`, so passing a monitor becomes a compile-time error.

## I — Interface segregation

A price label needs read access to prices. An interface that also exposes price changes gives that client an unnecessary dependency and permission.

```csharp
// Problem
interface IPriceBook
{
    decimal GetPrice(string item);
    void SetPrice(string item, decimal price);
}

class OldLabel
{
    public decimal Read(IPriceBook prices, string item) => prices.GetPrice(item);
}

// Improvement
interface IPriceReader { decimal GetPrice(string item); }
interface IPriceWriter { void SetPrice(string item, decimal price); }

class Label
{
    public decimal Read(IPriceReader prices, string item) => prices.GetPrice(item);
}
```

The inventory editor can still request both interfaces. The label only needs the reader.

## D — Dependency inversion

An order service that writes directly to the console decides both when and how to send a confirmation. Let the service depend on a small notification interface and pass in a delivery method when constructing it.

```csharp
// Problem
class ConsoleOrders
{
    public void Confirm(int id) => Console.WriteLine($"Order {id} confirmed");
}

// Improvement
interface INotifier { void Send(string message); }

class ConsoleNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine(message);
}

class Orders
{
    private readonly INotifier notifier;

    public Orders(INotifier notifier)
    {
        this.notifier = notifier;
    }

    public void Confirm(int id) => notifier.Send($"Order {id} confirmed");
}
```

For example, `new Orders(new ConsoleNotifier()).Confirm(42)` prints a confirmation. A test can supply an implementation that records messages in memory.

## Further reading

- Microsoft Learn, [Architectural principles](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles)
- Microsoft Learn, [Interfaces in C#](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
