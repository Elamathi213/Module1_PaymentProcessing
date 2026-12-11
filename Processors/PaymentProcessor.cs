namespace PaymentProcessing.Processors;

/// <summary>
/// Abstract base class for every payment method.
/// The checkout pipeline only talks to this type, so it treats all payment methods uniformly.
/// </summary>
public abstract class PaymentProcessor
{
    // Protected property: accessible only inside this class and its derived classes
    protected decimal Amount { get; set; }

    // Set by the derived classes after processing
    protected bool IsSuccessful { get; set; }

    public string TransactionId { get; } = Guid.NewGuid().ToString("N")[..10].ToUpper();

    protected PaymentProcessor(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Payment amount must be greater than zero.", nameof(amount));
        }
        Amount = amount;
    }

    // Abstract method: each payment method MUST provide its own implementation
    public abstract void ProcessPayment();

    // Virtual property so each derived class can show its own name on the receipt
    public virtual string MethodName => "Generic Payment";

    // Concrete method: shared by all derived classes
    public void PrintReceipt()
    {
        Console.WriteLine("  ---------------- RECEIPT ----------------");
        Console.WriteLine($"  Transaction ID : {TransactionId}");
        Console.WriteLine($"  Payment Method : {MethodName}");
        Console.WriteLine($"  Amount         : Rs.{Amount:N2}");
        Console.WriteLine($"  Status         : {(IsSuccessful ? "SUCCESS" : "FAILED")}");
        Console.WriteLine($"  Date           : {DateTime.Now:dd-MMM-yyyy hh:mm tt}");
        Console.WriteLine("  -----------------------------------------\n");
    }
}
