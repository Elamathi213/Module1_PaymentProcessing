# Module 1 – C# Fundamentals & OOP
## E-Commerce Payment Processing System

### Problem Statement
Build an e-commerce payment system that supports multiple payment methods (Credit Card and PayPal).
Each method has its own validation and execution logic, but the checkout pipeline treats them uniformly.

### Requirements Covered

| # | Requirement | Where |
|---|-------------|-------|
| 1 | Abstract class `PaymentProcessor` | `Processors/PaymentProcessor.cs` |
| 1a | Protected property `Amount` | `PaymentProcessor.cs` |
| 1b | Abstract method `ProcessPayment()` | `PaymentProcessor.cs` |
| 1c | Concrete method `PrintReceipt()` showing the amount | `PaymentProcessor.cs` |
| 2 | Derived classes `CreditCardProcessor`, `PayPalProcessor` | `Processors/` |
| 3 | Unique `ProcessPayment()` logic (card authorization vs PayPal login) | each derived class |
| 4 | Dynamic polymorphism using `List<PaymentProcessor>` | `Program.cs` |

### OOP Concepts Used
- **Abstraction** – `PaymentProcessor` is abstract and cannot be instantiated.
- **Inheritance** – both processors inherit from `PaymentProcessor`.
- **Encapsulation** – card/PayPal details are `private`; `Amount` is `protected`.
- **Polymorphism** – `ProcessPayment()` and `MethodName` are overridden; the right version runs at runtime.

### Project Structure
```
Module1_PaymentProcessing/
├── Processors/
│   ├── PaymentProcessor.cs      (abstract base class)
│   ├── CreditCardProcessor.cs   (derived class)
│   └── PayPalProcessor.cs       (derived class)
├── Program.cs                   (checkout pipeline - polymorphism demo)
├── PaymentProcessing.csproj
└── README.md
```

### How to Run
Requires the .NET 8 SDK.
```bash
dotnet run
```

### Sample Output
```
[Credit Card] Processing Rs.2,499.00 for Arun Kumar...
  Contacting bank for authorization...
  Card payment authorized successfully.
  ---------------- RECEIPT ----------------
  Payment Method : Credit Card (XXXX-XXXX-XXXX-1234)
  Amount         : Rs.2,499.00
  Status         : SUCCESS
  -----------------------------------------
[PayPal] Processing Rs.899.50 for priya@example.com...
  Logging in to PayPal account...
  Login successful.
  ...
```
Two of the four sample payments fail on purpose (invalid CVV, low wallet balance) to show the validation logic.
