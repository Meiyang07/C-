namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // Task A. Keep the masked number and example email from the original project.
            string name = "Mayank Gurung";
            string address = "Pokhara, Nepal";
            string contactNumber = "+977 98XXXXXXXX";
            string email = "you@icp.edu.np";
            string college = "Informatics College Pokhara";
            string course = "BSc (Hons) Computing";
            int yearOfStudy = 3;

            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

            // Task B. The constructor stores this quote for later use.
            MotivationalQuote quote = new MotivationalQuote("Every program starts with a single line.");
            quote.PrintQuote();
        }
    }
}
