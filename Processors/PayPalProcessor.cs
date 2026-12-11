namespace PaymentProcessing.Processors;

/// <summary>PayPal payment: validates account login and checks wallet balance.</summary>
public class PayPalProcessor : PaymentProcessor
{
    private readonly string _email;
    private readonly string _password;
    private readonly decimal _walletBalance;

    public PayPalProcessor(decimal amount, string email, string password, decimal walletBalance)
        : base(amount)
    {
        _email = email;
        _password = password;
        _walletBalance = walletBalance;
    }

    public override string MethodName => $"PayPal ({_email})";

    public override void ProcessPayment()
    {
        Console.WriteLine($"[PayPal] Processing Rs.{Amount:N2} for {_email}...");

        if (!_email.Contains('@') || !_email.Contains('.'))
        {
            Fail("Invalid PayPal email address.");
            return;
        }

        Console.WriteLine("  Logging in to PayPal account...");
        if (_password.Length < 6)
        {
            Fail("Login failed - incorrect credentials.");
            return;
        }
        Console.WriteLine("  Login successful.");

        if (_walletBalance < Amount)
        {
            Fail($"Insufficient wallet balance (available Rs.{_walletBalance:N2}).");
            return;
        }

        IsSuccessful = true;
        Console.WriteLine($"  Payment completed. Remaining balance: Rs.{_walletBalance - Amount:N2}");
    }

    private void Fail(string reason)
    {
        IsSuccessful = false;
        Console.WriteLine($"  PayPal payment failed: {reason}");
    }
}
