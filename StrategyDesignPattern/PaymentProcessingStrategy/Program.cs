// Client code for payment processing strategies

using PaymentProcessingStrategy;

ShoppingCart cart = new();

cart.SetPaymentStrategy(new PayPalStrategy(
    email: "demoEmail@email.com",
    password: "demoPassword"
));
cart.Checkout(100.00m);

cart.SetPaymentStrategy(new CreditCardStrategy(
    name: "John Doe",
    cardNumber: "1234-5678-9012-3456",
    expirationDate: "12/25",
    cvv: "123"
));
cart.Checkout(250.00m);

cart.SetPaymentStrategy(new BankTransferStrategy(
    bankName: "Bank of Examples",
    accountNumber: "9876543210"
));
cart.Checkout(500.00m);