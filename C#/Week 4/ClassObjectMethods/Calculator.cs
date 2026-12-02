namespace ClassObjectMethods
{
    public class Calculator
    {
        // void: kehi return gardaina, print matra garcha
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // int: sum return garcha
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // num2 = 1 optional parameter ho
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}