# 🎯 Strategy Design Pattern

Welcome to the Strategy Design Pattern repository! This project explores one of the most elegant and practical design patterns in software development.

## 📚 What is the Strategy Pattern?

The **Strategy Pattern** is a behavioral design pattern that lets you define a family of algorithms, encapsulate each one, and make them interchangeable. In other words, it allows you to:

- **Isolate** different algorithms in separate classes
- **Select** the right algorithm at runtime
- **Swap** algorithms without changing the code that uses them

Think of it like choosing different travel strategies (car, bus, train) to reach your destination. The destination is the same, but the way you get there can vary! 🚗🚌🚂

### Key Benefits:
✅ **Flexibility**: Easily add or switch strategies without modifying existing code  
✅ **Maintainability**: Each strategy is in its own class (Single Responsibility Principle)  
✅ **Testability**: Test each strategy independently  
✅ **Open/Closed Principle**: Open for extension, closed for modification  

---

## 🛠️ Projects Included

### 1️⃣ **FirstStrategyExample** - The Basics

This is a simple demonstration of the Strategy pattern that shows the fundamental concept.

**What it does:**
- Defines different concrete strategies (A, B, C)
- Uses a Context class to execute the selected strategy
- Demonstrates how to switch between strategies at runtime

**Example Usage:**
```csharp
Context context = new();

context.SetStrategy(new ConcreteStrategyA());
context.ExecuteStrategy();  // Executes Strategy A

context.SetStrategy(new ConcreteStrategyB());
context.ExecuteStrategy();  // Executes Strategy B

context.SetStrategy(new ConcreteStrategyC());
context.ExecuteStrategy();  // Executes Strategy C
```

This simple example is perfect for understanding the core concept! 🎓

---

### 2️⃣ **PaymentProcessingStrategy** - Real-World Application

This is a more practical example showing how the Strategy pattern solves real business problems.

**What it does:**
- Processes payments using different payment methods
- Supports multiple payment strategies: PayPal, Credit Card, and Bank Transfer
- Uses a ShoppingCart that can switch between payment methods seamlessly

**Example Usage:**
```csharp
ShoppingCart cart = new();

// Pay with PayPal
cart.SetPaymentStrategy(new PayPalStrategy(
    email: "user@email.com",
    password: "securePassword"
));
cart.Checkout(100.00m);

// Pay with Credit Card
cart.SetPaymentStrategy(new CreditCardStrategy(
    name: "John Doe",
    cardNumber: "1234-5678-9012-3456",
    expirationDate: "12/25",
    cvv: "123"
));
cart.Checkout(250.00m);

// Pay with Bank Transfer
cart.SetPaymentStrategy(new BankTransferStrategy(
    bankName: "My Bank",
    accountNumber: "1234567890"
));
cart.Checkout(500.00m);
```

This example shows how flexible the pattern is when handling real-world scenarios! 💳

---

## 📁 Project Structure

```
StrategyDesignPattern/
├── FirstStrategyExample/
│   ├── IStrategy.cs              # Strategy interface
│   ├── Context.cs                # Context that uses strategies
│   ├── ConcreteStrategyA.cs       # Implementation of Strategy A
│   ├── ConcreteStrategyB.cs       # Implementation of Strategy B
│   ├── ConcreteStrategyC.cs       # Implementation of Strategy C
│   └── Program.cs                # Demo code
│
└── PaymentProcessingStrategy/
    ├── IPaymentStrategy.cs        # Payment strategy interface
    ├── ShoppingCart.cs            # Context for payment processing
    ├── CreditCardStrategy.cs       # Credit card payment
    ├── PayPalStrategy.cs           # PayPal payment
    ├── BankTransferStrategy.cs     # Bank transfer payment
    └── Program.cs                # Demo code
```

---

## 🚀 How to Run

### FirstStrategyExample
```bash
cd FirstStrategyExample
dotnet run
```

### PaymentProcessingStrategy
```bash
cd PaymentProcessingStrategy
dotnet run
```

**Real-world examples:**
- 💰 Payment processing (credit card, PayPal, crypto, etc.)
- 🗺️ Route planning (fastest, shortest, scenic routes)
- 🎨 Image compression (JPEG, PNG, WebP algorithms)
- 📊 Sorting algorithms (QuickSort, MergeSort, BubbleSort)
- 🔐 Authentication methods (OAuth, JWT, Basic Auth)

---

## 📝 Summary

The **Strategy Pattern** is a powerful tool for writing flexible, maintainable code. By separating different algorithms into independent classes, you can easily swap implementations without affecting the rest of your codebase. Whether it's a simple proof of concept or a complex payment system, this pattern helps you write better software!
