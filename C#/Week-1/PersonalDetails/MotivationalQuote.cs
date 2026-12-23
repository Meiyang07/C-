namespace PersonalDetails
{
    public class MotivationalQuote
    {
        private readonly string _quote;

        public MotivationalQuote(string quote)
        {
            _quote = quote;
        }

        public void PrintQuote()
        {
            Console.WriteLine("========== Quote of the Day ==========");
            Console.WriteLine($"\"{_quote}\"");
        }
    }
}
