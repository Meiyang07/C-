namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: Objects and fields ----
            Student student1 = new Student { Name = "Amina", Age = 20, Course = "Computing" };
            Student student2 = new() { Name = "Ravi", Age = 21, Course = "Business" };

            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            Console.WriteLine();

            // ---- Task 2: Methods and return types ----
            Calculator calc = new Calculator();
            calc.PrintWelcome();
            int sum = calc.Add(7, 3);
            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");
            Console.WriteLine();

            // ---- Task 3: ref, out and params ----
            ParameterDemo demo = new ParameterDemo();
            int score = 5;
            demo.Increase(ref score);
            Console.WriteLine($"Score after Increase(ref): {score}");

            demo.GetFullName(out string fullName);
            Console.WriteLine($"Full name from out: {fullName}");
            Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
            Console.WriteLine($"SumAll(): {demo.SumAll()}");
            Console.WriteLine();

            // ---- Task 4: Constructors ----
            Player defaultPlayer = new Player();
            Player configuredPlayer = new Player("Amina", 3, 100);
            Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
            Console.WriteLine();

            // ---- Task 5: Enums and records ----
            Console.Write("Enter a day (e.g. Sunday): ");
            string day = Console.ReadLine()?.Trim() ?? "";
            DayType dayType =
                day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
                    ? DayType.Weekend
                    : DayType.Weekday;
            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                Title = "The Lord of the Rings",
                Price = 19.99
            };
            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();

            // ---- Task 6: Debugging integer division ----
            if (!ReadNumber("Enter marks: ", out int marks) ||
                !ReadNumber("Enter total: ", out int total))
            {
                Console.WriteLine("Input ended before the calculation was complete.");
                return;
            }

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                // Breakpoint 1. With two integers, 85 / 100 truncates to 0 before multiplication.
                double buggyPercentage = marks / total * 100;
                double correctPercentage = (double)marks / total * 100;

                // Breakpoint 2. The cast keeps the fraction, so 0.85 * 100 gives 85.
                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Set breakpoints before and after the calculation. Press F10 to step.");
            }

            Console.WriteLine();
            Console.WriteLine("See Task7-Research.md in the Week 4 folder for the written answer.");

            static bool ReadNumber(string prompt, out int number)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    if (input == null)
                    {
                        number = 0;
                        return false;
                    }

                    if (int.TryParse(input, out number) && number >= 0)
                    {
                        return true;
                    }
                    Console.WriteLine("Please enter a valid whole number.");
                }
            }
        }
    }
}
