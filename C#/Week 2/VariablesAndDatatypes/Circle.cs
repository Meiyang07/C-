namespace VariablesAndDatatypes
{
    public class Circle
    {
        public const double PI = 3.14;

        public double Area(double radius) => PI * radius * radius;

        public double Perimeter(double radius) => 2 * PI * radius;
    }
}
