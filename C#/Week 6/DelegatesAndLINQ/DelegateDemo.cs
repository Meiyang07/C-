namespace DelegatesAndLINQ;

// Task 6a — Both operations match this delegate's signature.
public delegate int Calculate(int a, int b);

public static class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;
}

// Task 6b — Each strategy returns the price after the discount.
public delegate double DiscountStrategy(double price);

public static class Discount
{
    public static double FestivalDiscount(double price) => price * 0.80;
    public static double SeasonalDiscount(double price) => price * 0.90;
    public static double NoDiscount(double price) => price;
}

public static class Pricing
{
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);
}
