namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // ref: caller ko original variable change huncha
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // out: method le value assign garnai parcha
        public void GetFullName(out string fullname)
        {
            fullname = "Krish dada";
        }

        // params: jati pani int pathauna milcha
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum = sum + number;
            }
            return sum;
        }
    }
}