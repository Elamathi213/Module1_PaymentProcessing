namespace PaymentProcessing.Processors;

/// <summary>Credit card payment: validates card details and simulates bank authorization.</summary>
public class CreditCardProcessor : PaymentProcessor
{
    private readonly string _cardNumber;
    private readonly string _cardHolder;
    private readonly string _cvv;
    private readonly DateTime _expiryDate;

    public CreditCardProcessor(decimal amount, string cardNumber, string cardHolder, string cvv, DateTime expiryDate)
        : base(amount)
    {
        _cardNumber = cardNumber.Replace(" ", "");
        _cardHolder = cardHolder;
        _cvv = cvv;
        _expiryDate = expiryDate;
    }

    public override string MethodName => $"Credit Card ({MaskCardNumber()})";

    public override void ProcessPayment()
    {
        Console.WriteLine($"[Credit Card] Processing Rs.{Amount:N2} for {_cardHolder}...");

        if (_cardNumber.Length != 16 || !_cardNumber.All(char.IsDigit))
        {
            Fail("Card number must contain exactly 16 digits.");
            return;
        }
        if (_cvv.Length != 3 || !_cvv.All(char.IsDigit))
        {
            Fail("CVV must contain exactly 3 digits.");
            return;
        }
        if (_expiryDate < DateTime.Today)
        {
            Fail("Card has expired.");
            return;
        }

        Console.WriteLine("  Contacting bank for authorization...");
        Console.WriteLine($"  Authorization code {Random.Shared.Next(100000, 999999)} received.");
        IsSuccessful = true;
        Console.WriteLine("  Card payment authorized successfully.");
    }

    private void Fail(string reason)
    {
        IsSuccessful = false;
        Console.WriteLine($"  Card authorization failed: {reason}");
    }

    private string MaskCardNumber() =>
        _cardNumber.Length >= 4 ? $"XXXX-XXXX-XXXX-{_cardNumber[^4..]}" : "XXXX";
}
