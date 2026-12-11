using PaymentProcessing.Processors;

Console.WriteLine("=========================================");
Console.WriteLine("   E-Commerce Payment Processing System");
Console.WriteLine("=========================================\n");

// Dynamic polymorphism: the list holds the BASE type,
// but each object is a different DERIVED type.
List<PaymentProcessor> payments = new()
{
    new CreditCardProcessor(2499.00m, "4111 1111 1111 1234", "Arun Kumar", "123", new DateTime(2028, 12, 31)),
    new PayPalProcessor(899.50m, "priya@example.com", "secure@123", 5000.00m),
    new CreditCardProcessor(15000.00m, "5500 0000 0000 9876", "Karthik", "45", new DateTime(2027, 6, 30)),   // invalid CVV
    new PayPalProcessor(7200.00m, "divya@example.com", "divya#2026", 3000.00m)                               // low balance
};

// The checkout pipeline treats every payment uniformly.
// The correct ProcessPayment() is chosen at RUNTIME based on the actual object type.
foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();
}

Console.WriteLine($"Total payments processed: {payments.Count}");
