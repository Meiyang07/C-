# Task 7 — How constructors help software development

A constructor runs when a program creates an object with `new`. In [Task 4](ClassObjectMethods/Player.cs), `new Player("Amina", 3, 100)` sets the name, level and health together. The parameterless constructor uses the field initializers, so even `new Player()` starts at level 1 with 100 health. If the game's starting health changes, the developer can update that default in one place. Every caller that uses the default then gets the new value.

Requiring arguments makes it harder to leave a field unset. Checking those arguments before construction finishes also prevents invalid objects from reaching the rest of the program. A bank account can reject a blank owner or a negative opening balance. A hotel reservation can reject a checkout date that precedes check-in. An HTTP request can require a valid URL and a method such as `GET`. Each check puts the error close to its cause, where the caller can correct the input.

## Example

The constructor checks both inputs. The properties are read-only so callers cannot bypass those checks by assigning new values later.

```csharp
public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; }

    public BankAccount(string owner, decimal openingBalance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        ArgumentOutOfRangeException.ThrowIfNegative(openingBalance);
        Owner = owner.Trim();
        Balance = openingBalance;
    }
}
```

## Sources

- [Week 4 lecture notes, section 7 on constructors](Week%204%20Lecture%20Notes.md#7-constructors)
- [Microsoft Learn, Constructors](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Microsoft Learn, Objects and classes](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects)
