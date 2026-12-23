namespace OOPPrinciples;

public class Teacher
{
    public string Name { get; set; } = "";

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Only a virtual or abstract method can be overridden in a subclass.
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
    }
}
