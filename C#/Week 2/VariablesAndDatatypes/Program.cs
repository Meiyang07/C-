using System.Globalization;

namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----
            string userName = "Mayank Gurung";
            int luckyNumber = 7; // Example from the workshop.
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");

            // ---- Task 2: constants ----
            // Reassigning PI causes CS0131 because a constant has a fixed value.
            Circle circle = new Circle();
            double radius = 5;
            Console.WriteLine($"PI = {Circle.PI}");
            Console.WriteLine($"Area for radius {radius} = {circle.Area(radius):F2}");
            Console.WriteLine($"Perimeter for radius {radius} = {circle.Perimeter(radius):F2}");

            // ---- Task 3: data types and type conversion ----
            byte tiny = 200;
            short small = 30000;
            int number = 42;
            long population = 8_000_000_000L;
            float temperature = 23.5f;
            double distance = 12.75;
            decimal price = 149.50m;
            char grade = 'A';
            bool passed = true;

            string numberAsText = number.ToString();
            double parsedNumber = double.Parse("3.14", CultureInfo.InvariantCulture);

            Console.WriteLine();
            Console.WriteLine($"byte           = {tiny,-12} (type: byte)");
            Console.WriteLine($"short          = {small,-12} (type: short)");
            Console.WriteLine($"int            = {number,-12} (type: int)");
            Console.WriteLine($"long           = {population,-12} (type: long)");
            Console.WriteLine($"float          = {temperature,-12} (type: float)");
            Console.WriteLine($"double         = {distance,-12} (type: double)");
            Console.WriteLine($"decimal        = {price,-12} (type: decimal)");
            Console.WriteLine($"char           = {grade,-12} (type: char)");
            Console.WriteLine($"bool           = {passed,-12} (type: bool)");
            Console.WriteLine($"int to string  = {numberAsText,-12} (type: string)");
            Console.WriteLine($"text to double = {parsedNumber,-12} (type: double)");

            // ---- Task 4: arrays and Array methods ----
            int[] numbers = { 42, 7, 19, 3, 88 };
            Console.WriteLine();
            Console.WriteLine($"Original : {string.Join(", ", numbers)}");
            Array.Sort(numbers);
            Console.WriteLine($"Sorted   : {string.Join(", ", numbers)}");
            Array.Reverse(numbers);
            Console.WriteLine($"Reversed : {string.Join(", ", numbers)}");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"  [{i}] = {numbers[i]}");
            }
            Console.WriteLine($"IndexOf(19)  = {Array.IndexOf(numbers, 19)}");
            Console.WriteLine($"IndexOf(100) = {Array.IndexOf(numbers, 100)}");

            // ---- Task 5: DateTime and TimeSpan ----
            DateTime birthDate = new DateTime(2004, 3, 15); // Sample date from the workshop.
            DateTime today = DateTime.Now;
            TimeSpan ageSpan = today - birthDate;
            int years = (int)(ageSpan.TotalDays / 365.25);

            // Leap years can put the estimate a day early or late near a birthday.
            if (birthDate.AddYears(years) > today)
            {
                years--;
            }
            else if (birthDate.AddYears(years + 1) <= today)
            {
                years++;
            }

            Console.WriteLine();
            Console.WriteLine($"Birth date : {birthDate:yyyy-MM-dd}");
            Console.WriteLine($"Today      : {today:yyyy-MM-dd}");
            Console.WriteLine($"Total days : {(int)ageSpan.TotalDays}");
            Console.WriteLine($"Age        : {years} years");
            Console.WriteLine($"Birth + 10 days : {birthDate.AddDays(10):yyyy-MM-dd}");

            // ---- Task 6: List<T> and Dictionary<K,V> ----
            List<string> fruits = new() { "Apple", "Mango", "Banana" };
            fruits.Add("Orange");
            fruits.Remove("Mango");

            Console.WriteLine();
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"  {fruit}");
            }

            Dictionary<int, string> byId = new()
            {
                { 1, "Apple" },
                { 2, "Mango" },
                { 3, "Banana" }
            };
            byId.Add(4, "Orange");
            foreach (KeyValuePair<int, string> pair in byId)
            {
                Console.WriteLine($"  {pair.Key} -> {pair.Value}");
            }
        }
    }
}
