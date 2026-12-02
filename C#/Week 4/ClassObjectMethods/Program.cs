namespace ClassObjectMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                RunExercise(args[0]);
                return;
            }

            while (true)
            {
                Console.WriteLine("Week 4 — choose an exercise");
                Console.WriteLine("1. Student — fields and objects");
                Console.WriteLine("2. Calculator — methods");
                Console.WriteLine("3. ParameterDemo — ref, out, params");
                Console.WriteLine("4. Player — constructors");
                Console.WriteLine("5. DayType and Book — enums and records");
                Console.WriteLine("6. Percentage — debugging example");
                Console.WriteLine("A. Run all exercises");
                Console.WriteLine("0. Exit");
                Console.Write("Your choice: ");

                string? choice = Console.ReadLine();
                if (choice is null || choice.Trim() == "0") return;

                RunExercise(choice);
                Console.WriteLine();
            }
        }

        static void RunExercise(string choice)
        {
            switch (choice.Trim().ToLowerInvariant())
            {
                case "1":
                case "student":
                    RunStudent();
                    break;
                case "2":
                case "calculator":
                    RunCalculator();
                    break;
                case "3":
                case "parameters":
                case "parameterdemo":
                    RunParameters();
                    break;
                case "4":
                case "player":
                    RunPlayer();
                    break;
                case "5":
                case "book":
                case "daytype":
                    RunEnumsAndRecords();
                    break;
                case "6":
                case "percentage":
                    RunPercentage();
                    break;
                case "a":
                case "all":
                    RunStudent();
                    RunCalculator();
                    RunParameters();
                    RunPlayer();
                    RunEnumsAndRecords();
                    RunPercentage();
                    Console.WriteLine("Task 7 is a written research activity — see the workshop document.");
                    break;
                case "0":
                case "exit":
                    break;
                default:
                    Console.WriteLine("Choose 1–6, A for all exercises, or 0 to exit.");
                    break;
            }
        }

        static void RunStudent()
        {
            Student student1 = new Student();
            student1.Name = "Amina";
            student1.Age = 20;
            student1.Course = "Computing";

            Student student2 = new Student();
            student2.Name = "Ravi";
            student2.Age = 21;
            student2.Course = "Business";

            Student.StudentCount = 2;   // class ko naam bata access

            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            Console.WriteLine();
        }

        static void RunCalculator()
        {
            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(7, 3);
            Console.WriteLine($"Add(7, 3): {sum}");
            Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
            Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");   // default num2 = 1
            Console.WriteLine();
        }

        static void RunParameters()
        {
            ParameterDemo demo = new ParameterDemo();

            int score = 5;
            demo.Increase(ref score);               // call garda pani ref lekhnu parcha
            Console.WriteLine($"Score after Increase(ref): {score}");

            demo.GetFullName(out string fullName);  // call garda pani out lekhnu parcha
            Console.WriteLine($"Full name from out: {fullName}");

            Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
            Console.WriteLine();
        }

        static void RunPlayer()
        {
            Player defaultPlayer = new Player();                     // default constructor chalcha
            Player configuredPlayer = new Player("Amina", 3, 100);   // parameterized constructor chalcha

            Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
            Console.WriteLine();
        }

        static void RunEnumsAndRecords()
        {
            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ?? "";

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

            (string title, string author, double price) = secondBook;   // deconstruction
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();
        }

        static void RunPercentage()
        {
            int marks = ReadNumber("Enter marks: ");
            int total = ReadNumber("Enter total: ");

            if (total == 0)
            {
                Console.WriteLine("Total must be greater than zero.");
            }
            else
            {
                double buggyPercentage = marks / total * 100;          // BUG: pahile integer division huncha
                double correctPercentage = (double)marks / total * 100;

                Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
                Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
                Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
            }

            Console.WriteLine();
        }

        static int ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid whole number.");
            }
        }
    }
}
