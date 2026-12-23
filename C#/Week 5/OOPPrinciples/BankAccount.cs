namespace OOPPrinciples;

public class BankAccount
{
    private readonly string accountNumber;
    private double balance;

    public BankAccount(string accountNumber, double openingBalance)
    {
        this.accountNumber = accountNumber;
        if (double.IsFinite(openingBalance) && openingBalance > 0)
        {
            Balance = openingBalance;
        }
        else
        {
            // A new account can start empty until its first valid deposit.
            Console.WriteLine("Opening balance must be positive. Setting balance to 0.");
        }
    }

    public string AccountNumber => accountNumber;

    public double Balance
    {
        get => balance;
        private set
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Balance must be positive and finite.");
            }

            balance = value;
        }
    }

    public void Deposit(double amount)
    {
        if (!double.IsFinite(amount) || amount <= 0)
        {
            Console.WriteLine("Deposit rejected: amount must be positive.");
            return;
        }

        if (!double.IsFinite(Balance + amount))
        {
            Console.WriteLine("Deposit rejected: balance would be too large.");
            return;
        }

        Balance += amount;
        Console.WriteLine($"Deposited NPR{amount:F2}. New balance: NPR{Balance:F2}");
    }

    public void Withdraw(double amount)
    {
        if (!double.IsFinite(amount) || amount <= 0)
        {
            Console.WriteLine("Withdrawal rejected: amount must be positive.");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Withdrawal rejected: insufficient funds.");
            return;
        }

        // The workshop requires every change through the setter to leave a positive balance.
        if (amount == Balance)
        {
            Console.WriteLine("Withdrawal rejected: balance must stay positive.");
            return;
        }

        Balance -= amount;
        Console.WriteLine($"Withdrew NPR{amount:F2}. New balance: NPR{Balance:F2}");
    }
}
